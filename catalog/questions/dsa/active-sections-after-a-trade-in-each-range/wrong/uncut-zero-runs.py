def max_active_sections_after_trade(s: str, queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: the zeros beside each block are counted over the whole string, not cut at the query's ends.
    n = len(s)
    total = s.count("1")
    starts, ends = [], []
    i = 0
    while i < n:
        if s[i] == "1":
            j = i
            while j + 1 < n and s[j + 1] == "1":
                j += 1
            starts.append(i)
            ends.append(j)
            i = j + 1
        else:
            i += 1
    count = len(starts)
    gain_of = [0] * count
    for k in range(count):
        left = starts[k] - (ends[k - 1] if k > 0 else -1) - 1
        right = (starts[k + 1] if k + 1 < count else n) - ends[k] - 1
        gain_of[k] = left + right
    answers = []
    for l, r in queries:
        best = 0
        for k in range(count):
            if starts[k] > l and ends[k] < r:
                best = max(best, gain_of[k])
        answers.append(total + best)
    return answers
