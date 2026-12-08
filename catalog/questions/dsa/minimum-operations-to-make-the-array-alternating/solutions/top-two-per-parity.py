from collections import Counter


def minimum_operations(nums):
    n = len(nums)
    sizes = [(n + 1) // 2, n // 2]  # how many positions each parity has
    top = []
    for part in (nums[0::2], nums[1::2]):
        best = Counter(part).most_common(2)
        best += [(-1, 0)] * (2 - len(best))  # -1 is never a value in the array
        top.append(best)
    result = n
    for even_value, even_count in top[0]:
        for odd_value, odd_count in top[1]:
            if even_value != odd_value:
                result = min(result, (sizes[0] - even_count) + (sizes[1] - odd_count))
    return result
