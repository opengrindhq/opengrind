def count_good(nums: list[int], k: int) -> int:
    counts = {}
    pairs = 0  # equal pairs inside the window nums[left..right]
    total = 0
    left = 0
    for right, value in enumerate(nums):
        pairs += counts.get(value, 0)  # the new value pairs with each copy already inside
        counts[value] = counts.get(value, 0) + 1
        # Shrink from the left while the window keeps enough pairs.
        while pairs - (counts[nums[left]] - 1) >= k:
            outgoing = nums[left]
            pairs -= counts[outgoing] - 1
            counts[outgoing] -= 1
            left += 1
        if pairs >= k:
            total += left + 1  # every start from 0 up to left gives a good subarray
    return total
