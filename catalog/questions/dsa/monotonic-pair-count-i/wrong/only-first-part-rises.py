MOD = 1_000_000_007


def count_of_pairs(nums):
    # Wrong on purpose: only the first list is kept in order, so the second list may go up.
    ways = [1] * (nums[0] + 1)
    for i in range(1, len(nums)):
        next_ways = []
        for v in range(nums[i] + 1):
            total = sum(ways[: min(v, len(ways) - 1) + 1])
            next_ways.append(total % MOD)
        ways = next_ways
    return sum(ways) % MOD
