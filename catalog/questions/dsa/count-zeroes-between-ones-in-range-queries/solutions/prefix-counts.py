def count_zeros_between_ones(nums: list[int], queries: list[list[int]]) -> list[int]:
    n = len(nums)
    # prefix[i] is how many 1s sit before index i.
    prefix = [0]
    for v in nums:
        prefix.append(prefix[-1] + v)
    # next_one[i] is the nearest 1 at or after index i, or n if there is none.
    next_one = [n] * (n + 1)
    for i in range(n - 1, -1, -1):
        next_one[i] = i if nums[i] == 1 else next_one[i + 1]
    # prev_one[j] is the nearest 1 at or before index j, or -1 if there is none.
    prev_one = [-1] * n
    last = -1
    for j in range(n):
        if nums[j] == 1:
            last = j
        prev_one[j] = last
    result = []
    for l, r in queries:
        first = next_one[l]
        if first > r:
            result.append(0)
            continue
        last_one = prev_one[r]
        up_to_last = prefix[last_one + 1]
        before_first = prefix[first]
        ones = up_to_last - before_first
        span = last_one - first + 1
        result.append(span - ones)
    return result
