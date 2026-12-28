MOD = 10**9 + 7


def sum_of_good_subsequences(nums: list[int]) -> int:
    top = max(nums) + 2
    # Index v + 1 holds value v, so the neighbours v - 1 and v + 1 always have a cell.
    cnt = [0] * (top + 2)  # good subsequences that end with each value
    tot = [0] * (top + 2)  # their total sum
    answer = 0
    for x in nums:
        i = x + 1
        # How many good subsequences end one below x and one above it, and their totals.
        low = cnt[i - 1]
        high = cnt[i + 1]
        low_total = tot[i - 1]
        high_total = tot[i + 1]
        # Each one that x joins keeps its old sum and gains x.
        from_low = low_total + x * low
        from_high = high_total + x * high
        # The new element alone counts too.
        ways = 1 + low + high
        sums = (x + from_low + from_high) % MOD
        cnt[i] = (cnt[i] + ways) % MOD
        tot[i] = (tot[i] + sums) % MOD
        answer = (answer + sums) % MOD
    return answer
