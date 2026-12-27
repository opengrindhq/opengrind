def allow_requests(capacity: int, refill_per_second: int, timestamps: list[int]) -> list[bool]:
    # Tokens are counted in thousandths, so partial refills stay exact whole numbers.
    limit = capacity * 1000
    last = 0
    tokens = limit
    answers = []
    for t in timestamps:
        gap = t - last
        last = t
        earned = gap * refill_per_second
        level = min(limit, tokens + earned)
        tokens = level
        if level >= 1000:
            tokens -= 1000
            answers.append(True)
        else:
            answers.append(False)
    return answers
