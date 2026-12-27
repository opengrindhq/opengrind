def allow_requests(capacity: int, refill_per_second: int, timestamps: list[int]) -> list[bool]:
    # Wrong on purpose: the refill is added but never capped at capacity.
    limit = capacity * 1000
    last = 0
    tokens = limit
    answers = []
    for t in timestamps:
        gap = t - last
        last = t
        earned = gap * refill_per_second
        level = tokens + earned
        tokens = level
        if level >= 1000:
            tokens -= 1000
            answers.append(True)
        else:
            answers.append(False)
    return answers
