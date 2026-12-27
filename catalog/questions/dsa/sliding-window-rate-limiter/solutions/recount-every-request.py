def allow_requests(user_ids: list[int], times: list[int], limit: int, window: int) -> list[bool]:
    answers = []
    for i in range(len(user_ids)):
        user = user_ids[i]
        now = times[i]
        start = now - window  # times at start or before are too old
        count = 0
        refused = False
        for j in range(i + 1):
            if user_ids[j] != user:
                continue
            if times[j] > start:
                count += 1
            if j < i and not answers[j]:
                refused = True
        allowed = count <= limit and not refused
        answers.append(allowed)
    return answers
