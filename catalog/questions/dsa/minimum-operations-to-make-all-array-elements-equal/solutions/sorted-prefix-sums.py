def min_operations(nums: list[int], queries: list[int]) -> list[int]:
    values = sorted(nums)
    n = len(values)
    prefix = [0]  # prefix[k] is the sum of the k smallest values
    for value in values:
        prefix.append(prefix[-1] + value)
    total = prefix[n]
    answers = []
    for target in queries:
        # Binary search: how many values are at most the target?
        left, right = 0, n
        while left < right:
            mid = (left + right) // 2
            if values[mid] <= target:
                left = mid + 1
            else:
                right = mid
        small_count = left
        large_count = n - small_count
        small_sum = prefix[small_count]
        large_sum = total - small_sum
        small_block = small_count * target
        large_block = large_count * target
        rise = small_block - small_sum  # steps up, for the values at most the target
        fall = large_sum - large_block  # steps down, for the values above it
        answers.append(rise + fall)
    return answers
