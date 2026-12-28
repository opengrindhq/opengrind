def all_unique_in_ranges(nums: list[int], queries: list[list[int]]) -> list[bool]:
    n = len(nums)
    last = {}  # value -> the index it was last seen at
    prev = []  # prev[i] is the link of i: where nums[i] last appeared before i, or -1
    for i, v in enumerate(nums):
        link = last.get(v, -1)
        prev.append(link)
        last[v] = i
    table = [prev]  # table[k][i] is the largest link among the 2^k positions from i
    size = 2
    while size <= n:
        half = size // 2
        below = table[-1]
        row = []
        table.append(row)
        for start in range(n - size + 1):
            first = below[start]  # the block's first half
            second = below[start + half]  # its second half
            row.append(max(first, second))
        size *= 2
    answers = []
    for l, r in queries:
        length = r - l + 1
        k = length.bit_length() - 1
        span = 1 << k  # the largest power of two that fits
        tail = r - span + 1  # the second block ends at r
        front = table[k][l]
        back = table[k][tail]
        top = max(front, back)
        answers.append(top < l)  # every link leaves the range
    return answers
