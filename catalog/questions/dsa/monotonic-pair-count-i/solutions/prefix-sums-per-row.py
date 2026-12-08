MOD = 1_000_000_007


def count_of_pairs(nums):
    # ways[v] counts the valid prefixes whose first value at the current index is v.
    ways = [1] * (nums[0] + 1)
    for i in range(1, len(nums)):
        # The second part must not go up, so the first part has to climb by at least the rise in nums.
        rise = max(0, nums[i] - nums[i - 1])
        running = []
        total = 0
        for count in ways:
            total = (total + count) % MOD
            running.append(total)
        last = len(ways) - 1
        next_ways = []
        for v in range(nums[i] + 1):
            u = min(v - rise, last)
            next_ways.append(running[u] if u >= 0 else 0)
        ways = next_ways
    return sum(ways) % MOD
