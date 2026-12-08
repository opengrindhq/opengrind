MOD = 1_000_000_007


def count_of_pairs(nums):
    ways = [1] * (nums[0] + 1)
    for i in range(1, len(nums)):
        # The second part must not go up, so the first part has to climb by at least the rise in nums.
        rise = max(0, nums[i] - nums[i - 1])
        next_ways = []
        for v in range(nums[i] + 1):
            total = 0
            for u in range(len(ways)):
                if u + rise <= v:
                    total += ways[u]
            next_ways.append(total % MOD)
        ways = next_ways
    return sum(ways) % MOD
