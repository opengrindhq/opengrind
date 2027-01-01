def can_reverse_sort(nums: list[int]) -> bool:
    backwards = []
    for at in range(len(nums) - 1, -1, -1):
        backwards.append(nums[at])

    for i in range(1, len(backwards)):
        before = backwards[i - 1]
        after = backwards[i]
        if after < before:
            return False
    return True
