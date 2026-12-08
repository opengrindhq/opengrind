def finding_users_active_minutes(logs: list[list[int]], k: int) -> list[int]:
    minutes: dict[int, set[int]] = {}
    for user, minute in logs:
        minutes.setdefault(user, set()).add(minute)
    answer = [0] * k
    for seen in minutes.values():
        # The first item of the answer counts users with exactly 1 active minute.
        answer[len(seen) - 1] += 1
    return answer
