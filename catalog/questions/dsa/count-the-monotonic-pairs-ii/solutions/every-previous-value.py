MOD = 10**9 + 7


def count_of_pairs(nums: list[int]) -> int:
    ways = [1] * (nums[0] + 1)
    for i in range(1, len(nums)):
        step = max(0, nums[i] - nums[i - 1])
        nxt = [0] * (nums[i] + 1)
        for w in range(nums[i] + 1):
            # An earlier value v works when v + step <= w: arr1 does not go down and arr2 does not go up.
            for v in range(len(ways)):
                if v <= w - step:
                    nxt[w] += ways[v]
            nxt[w] %= MOD
        ways = nxt
    return sum(ways) % MOD
