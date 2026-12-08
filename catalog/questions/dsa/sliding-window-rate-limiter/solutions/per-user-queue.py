from collections import deque


def allow_requests(user_ids: list[int], times: list[int], limit: int, window: int) -> list[bool]:
    history = {}
    refused = set()
    answers = []
    for user, now in zip(user_ids, times):
        if user in refused:
            answers.append(False)
            continue
        recent = history.setdefault(user, deque())
        while recent and recent[0] <= now - window:
            recent.popleft()
        recent.append(now)
        allowed = len(recent) <= limit
        if not allowed:
            refused.add(user)
        answers.append(allowed)
    return answers
