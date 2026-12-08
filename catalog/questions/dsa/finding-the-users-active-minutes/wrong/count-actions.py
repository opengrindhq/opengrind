def finding_users_active_minutes(logs: list[list[int]], k: int) -> list[int]:
    # Wrong on purpose: counts every action, so a minute the user repeats is counted again.
    actions: dict[int, int] = {}
    for user, _ in logs:
        actions[user] = actions.get(user, 0) + 1
    answer = [0] * k
    for count in actions.values():
        answer[count - 1] += 1
    return answer
