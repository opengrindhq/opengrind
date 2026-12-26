from bisect import bisect_left, bisect_right


def max_active_sections_after_trade(s: str, queries: list[list[int]]) -> list[int]:
    n = len(s)
    total = s.count("1")
    starts, ends = [], []  # the blocks of ones, in order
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
    # Zeros on the left and right of each block, in the whole string.
    zl = [starts[k] - (ends[k - 1] if k > 0 else -1) - 1 for k in range(count)]
    zr = [(starts[k + 1] if k + 1 < count else n) - ends[k] - 1 for k in range(count)]
    table = [[zl[k] + zr[k] for k in range(count)]]
    span = 1
    while 2 * span <= count:
        prev = table[-1]
        table.append([max(prev[k], prev[k + span]) for k in range(count - 2 * span + 1)])
        span *= 2

    def range_max(lo: int, hi: int) -> int:
        level = (hi - lo + 1).bit_length() - 1
        return max(table[level][lo], table[level][hi - (1 << level) + 1])

    answers = []
    for l, r in queries:
        gain = 0
        k_left = bisect_right(starts, l)  # first block starting after l
        k_right = bisect_left(ends, r) - 1  # last block ending before r
        if k_left <= k_right:
            # Only the first and last blocks can have zeros cut off by the query.
            for k in {k_left, k_right}:
                left = min(zl[k], starts[k] - l)
                right = min(zr[k], r - ends[k])
                gain = max(gain, left + right)
            if k_left + 1 <= k_right - 1:
                gain = max(gain, range_max(k_left + 1, k_right - 1))
        answers.append(total + gain)
    return answers
