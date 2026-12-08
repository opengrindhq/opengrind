MOD = 10**9 + 7


def sum_of_good_subsequences(nums: list[int]) -> int:
    top = max(nums) + 2
    # Index v + 1 holds value v, so the neighbours v - 1 and v + 1 always have a cell.
    cnt = [0] * (top + 2)  # good subsequences that end with each value
    tot = [0] * (top + 2)  # their total sum
    answer = 0
    for x in nums:
        i = x + 1
        # The new element alone, plus every good subsequence it can extend.
        ways = 1 + cnt[i - 1] + cnt[i + 1]
        # Each extended subsequence gains x in its sum.
        sums = (x + tot[i - 1] + x * cnt[i - 1] + tot[i + 1] + x * cnt[i + 1]) % MOD
        cnt[i] = (cnt[i] + ways) % MOD
        tot[i] = (tot[i] + sums) % MOD
        answer = (answer + sums) % MOD
    return answer
