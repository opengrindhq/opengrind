def make_similar(nums: list[int], target: list[int]) -> int:
    total = 0
    for parity in (0, 1):
        start = sorted(x for x in nums if x % 2 == parity)
        goal = sorted(y for y in target if y % 2 == parity)
        for have, want in zip(start, goal):
            gap = abs(have - want)
            total += gap
    return total // 4
