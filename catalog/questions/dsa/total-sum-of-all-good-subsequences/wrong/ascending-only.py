MOD = 10**9 + 7


def sum_of_good_subsequences(nums: list[int]) -> int:
    # Wrong on purpose: a new element only extends subsequences that rise to it, so drops by one are missed.
    top = max(nums) + 2
    cnt = [0] * (top + 2)
    tot = [0] * (top + 2)
    answer = 0
    for x in nums:
        i = x + 1
        ways = 1 + cnt[i - 1]
        sums = (x + tot[i - 1] + x * cnt[i - 1]) % MOD
        cnt[i] = (cnt[i] + ways) % MOD
        tot[i] = (tot[i] + sums) % MOD
        answer = (answer + sums) % MOD
    return answer
