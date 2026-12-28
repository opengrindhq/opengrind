def finding_users_active_minutes(logs: list[list[int]], k: int) -> list[int]:
    minutes: dict[int, set[int]] = {}
    for user, minute in logs:
        seen = minutes.setdefault(user, set())
        seen.add(minute)
    answer = [0] * k
    for active in minutes.values():
        count = len(active)
        # The first item, at index 0, counts users with exactly 1 active minute.
        place = count - 1
        answer[place] += 1
    return answer
