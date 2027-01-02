def count_good(nums: list[int], k: int) -> int:
    counts = {}  # how often each value appears in the window nums[left..right]
    pairs = 0  # equal pairs inside the window
    total = 0
    left = 0
    for right, value in enumerate(nums):
        copies = counts.get(value, 0)
        pairs += copies  # the new value pairs with each copy already inside
        counts[value] = copies + 1
        rest = pairs - (counts[nums[left]] - 1)  # the pairs that stay if the leftmost number goes
        while rest >= k:
            pairs = rest
            counts[nums[left]] -= 1
            left += 1
            rest = pairs - (counts[nums[left]] - 1)
        if pairs >= k:
            works = left + 1  # every start from 0 up to left gives a good subarray
            total += works
    return total
