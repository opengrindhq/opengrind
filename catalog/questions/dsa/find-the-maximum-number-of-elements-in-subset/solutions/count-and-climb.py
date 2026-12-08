from collections import Counter


def maximum_length(nums: list[int]) -> int:
    count = Counter(nums)
    best = 0
    # Any odd number of 1s is good, since 1 squares to itself.
    if count[1]:
        best = count[1] if count[1] % 2 else count[1] - 1
    for base in count:
        if base == 1:
            continue
        length, top = 0, base
        # Each square with two copies sits on both sides of the peak.
        while count.get(top, 0) >= 2:
            length += 2
            top = top * top
        # A single copy of the next square is the peak. Without one, the last pair gives up a copy.
        length += 1 if count.get(top, 0) == 1 else -1
        best = max(best, length)
    return best
