def max_score(nums: list[int]) -> int:
    total = sum(nums)
    size = 1 if len(nums) % 2 == 1 else 2  # how many elements stay at the end
    smallest = None
    for start in range(len(nums) - size + 1):
        end = start + size - 1
        block = nums[start]
        if size == 2:
            block += nums[end]
        if smallest is None or block < smallest:
            smallest = block
    return total - smallest
