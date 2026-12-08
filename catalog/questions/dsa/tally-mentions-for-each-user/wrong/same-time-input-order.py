def count_mentions(number_of_users: int, events: list[list[str]]) -> list[int]:
    # Wrong on purpose: events that share a time keep their input order, so a message can run before a status change at that time.
    mentions = [0] * number_of_users
    back_online_at = [0] * number_of_users
    for kind, timestamp, payload in sorted(events, key=lambda e: int(e[1])):
        now = int(timestamp)
        if kind == "OFFLINE":
            back_online_at[int(payload)] = now + 60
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
