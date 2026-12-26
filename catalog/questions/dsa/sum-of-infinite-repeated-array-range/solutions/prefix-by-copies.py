def repeated_range_sums(nums: list[int], queries: list[list[int]]) -> list[int]:
    MOD = 10**9 + 7
    n = len(nums)
    # prefix[k] is the sum of the first k values of nums.
    prefix = [0]
    for value in nums:
        prefix.append(prefix[-1] + value)
    copy_sum = prefix[n]

    # The sum of positions 1 to x.
    def upto(x):
        copies, rem = divmod(x, n)
        leftover = prefix[rem]
        total = copies * copy_sum + leftover
        return total

    answers = []
    for l, r in queries:
        up_to_r = upto(r)
        before_l = upto(l - 1)
        answers.append((up_to_r - before_l) % MOD)
    return answers
