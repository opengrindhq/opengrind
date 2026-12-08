def majority_element(nums):
    # Wrong on purpose: returns the first value that appears a second time.
    seen = set()
    for value in nums:
        if value in seen:
            return value
        seen.add(value)
