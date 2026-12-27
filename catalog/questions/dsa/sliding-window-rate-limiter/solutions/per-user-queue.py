from collections import deque


def allow_requests(user_ids: list[int], times: list[int], limit: int, window: int) -> list[bool]:
    history = {}  # user -> times still in the window, oldest at the front
    refused = set()  # users who went over the limit once
    answers = []
    for user, now in zip(user_ids, times):
        start = now - window  # times at start or before are too old
        if user in refused:
            answers.append(False)
            continue
        recent = history.setdefault(user, deque())
        while recent and recent[0] <= start:
            recent.popleft()
        recent.append(now)
        count = len(recent)
        allowed = count <= limit
        if not allowed:
            refused.add(user)
        answers.append(allowed)
    return answers
