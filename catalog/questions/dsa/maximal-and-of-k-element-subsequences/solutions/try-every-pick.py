from itertools import combinations

MOD = 1000000007


def max_and_count(nums: list[int], k: int) -> list[int]:
    best = -1  # below any AND, so the first pick always takes over
    count = 0
    for pick in combinations(range(len(nums)), k):  # k positions
        value = nums[pick[0]]
        for p in pick:
            value &= nums[p]
        if value > best:
            best = value
            count = 1
        elif value == best:
            count += 1
    return [best, count % MOD]
