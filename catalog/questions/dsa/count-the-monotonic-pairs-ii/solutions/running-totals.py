MOD = 10**9 + 7


def count_of_pairs(nums: list[int]) -> int:
    # ways[v] counts the arrays so far whose first array is v at the current position.
    ways = [1] * (nums[0] + 1)
    for i in range(1, len(nums)):
        # The second array can only fall, so the first array rises by at least the rise in nums.
        step = max(0, nums[i] - nums[i - 1])
        totals = []
        running = 0
        for count in ways:
            running = (running + count) % MOD
            totals.append(running)
        nxt = [0] * (nums[i] + 1)
        for w in range(nums[i] + 1):
            top = min(len(ways) - 1, w - step)
            if top >= 0:
                nxt[w] = totals[top]
        ways = nxt
    return sum(ways) % MOD
