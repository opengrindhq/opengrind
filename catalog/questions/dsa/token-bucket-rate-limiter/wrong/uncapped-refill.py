def allow_requests(capacity: int, refill_per_second: int, timestamps: list[int]) -> list[bool]:
    # Wrong on purpose: the refill is added but never capped at capacity.
    tokens = capacity * 1000
    last = 0
    answers = []
    for t in timestamps:
        tokens += (t - last) * refill_per_second
        last = t
        if tokens >= 1000:
            tokens -= 1000
            answers.append(True)
        else:
            answers.append(False)
    return answers
