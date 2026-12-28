def count_mentions(number_of_users: int, events: list[list[str]]) -> list[int]:
    mentions = [0] * number_of_users
    # A user is online at any time from their return time on; 0 means they never went offline.
    back_online_at = [0] * number_of_users
    # A status change at a time is applied before any message at that time.
    ordered = sorted(events, key=lambda e: (int(e[1]), e[0] != "OFFLINE"))
    for kind, timestamp, payload in ordered:
        now = int(timestamp)
        if kind == "OFFLINE":
            user = int(payload)
            back_online_at[user] = now + 60
        elif payload == "ALL":
            mentions = [count + 1 for count in mentions]
        elif payload == "HERE":
            for user in range(number_of_users):
                if back_online_at[user] <= now:
                    mentions[user] += 1
        else:
            for token in payload.split():
                mentions[int(token[2:])] += 1
    return mentions
