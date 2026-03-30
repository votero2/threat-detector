import pandas as pd

#Load logs
df = pd.read_csv(r"C:\VladRepo\API-Security-App-Sample\SharedData\api_logs.csv")
risk_score = 0

#Convert timestamp
df["timestamp"] = pd.to_datetime(df["timestamp"])


print("==== API SECURITY REPORT ====\n")

#Rule 1: Too many requests per IP
request_per_ip = df.groupby("ip").size()

for ip, count in request_per_ip.items():
    if count > 5:
        risk_score += 2
        print(f"[Alert] High traffic from IP {ip}: {count} requests")

# Rule 2: Failed login attempts
failed_logins = df[(df["endpoint"] == "/api/login") & (df["status"] == 401)]
failed_counts = failed_logins.groupby("ip").size()

for ip, count in failed_counts.items():
    if count >= 3:
        risk_score += 3
        print(f"[ALERT] Possible brute force from IP {ip}: {count} failed logins")

#Rule 3: Sequential client access (possible scraping)
client_access = df[df["endpoint"].str.contains("/api/clients")]

for user, group in client_access.groupby("userId"):
    unique_clients = group["endpoint"].nunique()
    if unique_clients >= 5:
        risk_score += 4
        print(f"[ALERT] Possible data scraping by user {user}: accessed {unique_clients} clients")

df_scored = df.sort_values("timestamp")

for ip, group in df_scored.groupby("ip"):
    time_diff = group["timestamp"].diff().dt.seconds

    if(time_diff < 2).sum() > 3:
        print(f"[ALERT] Rapid requests from IP {ip}")

print(f"\nOverall Risk Score: {risk_score}")
with open(r"C:\VladRepo\API-Security-App-Sample\security_report.txt","w") as f:
    f.write("API SECURITY REPORT\n")
    f.write(f"Risk Score: {risk_score}\n")

print("\n========= END OF REPORT ========")
