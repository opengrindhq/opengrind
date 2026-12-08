def count_elements(nums: list[int]) -> int:
    # Wrong on purpose: only the two neighbours of each entry are checked.
    count = 0
    for i, x in enumerate(nums):
        around = []
        if i > 0:
            around.append(nums[i - 1])
        if i + 1 < len(nums):
            around.append(nums[i + 1])
        if any(y < x for y in around) and any(y > x for y in around):
            count += 1
    return count
