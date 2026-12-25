def smallest_range_i(nums: list[int], k: int) -> int:
    smallest = nums[0]
    largest = nums[0]
    for value in nums:
        smallest = min(smallest, value)
        largest = max(largest, value)
    # The smallest value can rise by k at most, and the largest can drop by k at most.
    raised = smallest + k
    lowered = largest - k
    gap = lowered - raised
    # Below zero, the two have passed each other, so every value can become the same number.
    answer = max(0, gap)
    return answer
