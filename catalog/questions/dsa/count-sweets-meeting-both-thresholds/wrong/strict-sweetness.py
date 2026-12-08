def count_suitable_sweets(sweet: list[int], expiry: list[int], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: sweetness must be at least X, but this counts only sweetness strictly above X.
    answers = []
    for x, y in queries:
        count = 0
        for s, e in zip(sweet, expiry):
            if s > x and e > y:
                count += 1
        answers.append(count)
    return answers
