def allow_requests(capacity: int, refill_per_second: int, timestamps: list[int]) -> list[bool]:
    # Tokens are counted in thousandths, so partial refills stay exact whole numbers.
    limit = capacity * 1000
    tokens = limit
    last = 0
    answers = []
    for t in timestamps:
        tokens = min(limit, tokens + (t - last) * refill_per_second)
        last = t
        if tokens >= 1000:
            tokens -= 1000
            answers.append(True)
        else:
            answers.append(False)
    return answers
