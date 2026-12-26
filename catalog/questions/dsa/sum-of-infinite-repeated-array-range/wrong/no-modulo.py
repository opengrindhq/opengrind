def repeated_range_sums(nums: list[int], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: the exact sum is returned without reducing it.
    n = len(nums)
    prefix = [0]
    for value in nums:
        prefix.append(prefix[-1] + value)
    copy_sum = prefix[n]

    def upto(x):
        copies, rem = divmod(x, n)
        leftover = prefix[rem]
        total = copies * copy_sum + leftover
        return total

    answers = []
    for l, r in queries:
        up_to_r = upto(r)
        before_l = upto(l - 1)
        answers.append(up_to_r - before_l)
    return answers
