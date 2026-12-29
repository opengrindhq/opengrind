def min_difference(nums: list[int], queries: list[list[int]]) -> list[int]:
    order = sorted(range(len(queries)), key=lambda i: queries[i][1])  # smallest right end first
    last = [-1] * 101  # last[v]: the last index where v was read, -1 before the first
    answers = [-1] * len(queries)
    at = 0
    for qi in order:
        l, r = queries[qi]
        while at <= r:
            value = nums[at]
            last[value] = at
            at += 1
        values = [v for v in range(1, 101) if last[v] >= l]  # each value inside the window, in order
        best = -1
        for i in range(len(values) - 1):
            if best == -1 or values[i + 1] - values[i] < best:
                low, high = values[i], values[i + 1]  # the closest pair so far
                best = high - low
        answers[qi] = best
    return answers
