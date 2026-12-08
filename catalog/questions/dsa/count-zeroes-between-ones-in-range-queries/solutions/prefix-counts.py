def count_zeros_between_ones(nums: list[int], queries: list[list[int]]) -> list[int]:
    n = len(nums)
    prefix = [0] * (n + 1)
    for i, v in enumerate(nums):
        prefix[i + 1] = prefix[i] + v
    next_one = [n] * (n + 1)
    for i in range(n - 1, -1, -1):
        next_one[i] = i if nums[i] == 1 else next_one[i + 1]
    prev_one = [-1] * n
    last = -1
    for i in range(n):
        if nums[i] == 1:
            last = i
        prev_one[i] = last
    result = []
    for l, r in queries:
        first = next_one[l]
        if first > r:
            result.append(0)
            continue
        last_one = prev_one[r]
        ones = prefix[last_one + 1] - prefix[first]
        result.append((last_one - first + 1) - ones)
    return result
