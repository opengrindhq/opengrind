MOD = 10**9 + 7


def count_of_pairs(nums: list[int]) -> int:
    # Wrong on purpose: arr2 is never checked to stop rising, so only arr1's rule is applied.
    ways = [1] * (nums[0] + 1)
    for i in range(1, len(nums)):
        totals = []
        running = 0
        for count in ways:
            running = (running + count) % MOD
            totals.append(running)
        ways = [totals[min(len(ways) - 1, w)] for w in range(nums[i] + 1)]
    return sum(ways) % MOD
