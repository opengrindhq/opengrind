def repeated_range_sums(nums: list[int], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: the leftover is read from the front of nums, wherever the range starts.
    MOD = 10**9 + 7
    n = len(nums)
    prefix = [0]
    for value in nums:
        prefix.append(prefix[-1] + value)
    copy_sum = prefix[n]
    answers = []
    for q, (l, r) in enumerate(queries):
        length = r - l + 1
        copies, rem = divmod(length, n)
        leftover = prefix[rem]
        answers.append((copies * copy_sum + leftover) % MOD)
    return answers
