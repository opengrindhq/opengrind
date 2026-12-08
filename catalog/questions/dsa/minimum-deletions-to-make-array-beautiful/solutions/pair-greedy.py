def min_deletion(nums: list[int]) -> int:
    kept = 0  # how many elements are kept so far
    opener = None  # the kept value that starts the pair being filled
    deleted = 0
    for x in nums:
        if kept % 2 == 0:
            opener = x
            kept += 1
        elif x != opener:
            kept += 1
        else:
            deleted += 1
    if kept % 2:
        deleted += 1
    return deleted
