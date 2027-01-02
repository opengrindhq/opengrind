def find_lonely(nums: list[int]) -> list[int]:
    # Wrong on purpose: it looks at the items beside each number, but a neighbouring value can sit anywhere in the array.
    lonely = []
    for i, x in enumerate(nums):
        beside = nums[max(0, i - 1):i] + nums[i + 1:i + 2]
        if nums.count(x) == 1 and x - 1 not in beside and x + 1 not in beside:
            lonely.append(x)
    return lonely
