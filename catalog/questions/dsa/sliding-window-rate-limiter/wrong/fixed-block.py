def allow_requests(user_ids: list[int], times: list[int], limit: int, window: int) -> list[bool]:
    # Wrong on purpose: counts per fixed block of `window` seconds, not over the last `window` seconds.
    counts = {}
    refused = set()
    answers = []
    for user, now in zip(user_ids, times):
        if user in refused:
            answers.append(False)
            continue
        key = (user, now // window)
        counts[key] = counts.get(key, 0) + 1
        allowed = counts[key] <= limit
        if not allowed:
            refused.add(user)
        answers.append(allowed)
    return answers
