from collections import Counter


def maximum_length(nums: list[int]) -> int:
    # Wrong on purpose: always counts a peak, even when the square it needs is missing.
    count = Counter(nums)
    best = 0
    if count[1]:
        best = count[1] if count[1] % 2 else count[1] - 1
    for base in count:
        if base == 1:
            continue
        length, top = 0, base
        while count.get(top, 0) >= 2:
            length += 2
            top = top * top
        best = max(best, length + 1)
    return best
