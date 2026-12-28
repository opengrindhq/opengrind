MOD = 10**9 + 7


def sum_of_good_subsequences(nums: list[int]) -> int:
    # Wrong on purpose: x is added once to each neighbour's total, not once for every subsequence it joins.
    top = max(nums) + 2
    cnt = [0] * (top + 2)
    tot = [0] * (top + 2)
    answer = 0
    for x in nums:
        i = x + 1
        low, high = cnt[i - 1], cnt[i + 1]
        low_total, high_total = tot[i - 1], tot[i + 1]
        from_low = low_total + x if low else 0
        from_high = high_total + x if high else 0
        ways = 1 + low + high
        sums = (x + from_low + from_high) % MOD
        cnt[i] = (cnt[i] + ways) % MOD
        tot[i] = (tot[i] + sums) % MOD
        answer = (answer + sums) % MOD
    return answer
