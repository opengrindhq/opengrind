def min_difference(nums: list[int], queries: list[list[int]]) -> list[int]:
    order = sorted(range(len(queries)), key=lambda i: queries[i][1])
    last = [-1] * 101
    answers = [-1] * len(queries)
    at = 0
    for qi in order:
        l, r = queries[qi]
        while at <= r:
            last[nums[at]] = at
            at += 1
        best = -1
        prev = -1
        for v in range(1, 101):
            if last[v] >= l:
                if prev != -1 and (best == -1 or v - prev < best):
                    best = v - prev
                prev = v
        answers[qi] = best
    return answers
