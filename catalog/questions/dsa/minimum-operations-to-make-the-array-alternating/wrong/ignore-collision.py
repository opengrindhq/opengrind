from collections import Counter


def minimum_operations(nums):
    # Wrong on purpose: takes the most common value at each parity without checking that the two differ.
    n = len(nums)
    even = Counter(nums[0::2]).most_common(1)
    odd = Counter(nums[1::2]).most_common(1)
    even_count = even[0][1] if even else 0
    odd_count = odd[0][1] if odd else 0
    return (n + 1) // 2 - even_count + n // 2 - odd_count
