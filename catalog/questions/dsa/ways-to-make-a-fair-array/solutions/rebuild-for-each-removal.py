def ways_to_make_fair(nums: list[int]) -> int:
    count = 0
    for skip in range(len(nums)):
        rest = nums[:skip] + nums[skip + 1:]
        if sum(rest[0::2]) == sum(rest[1::2]):
            count += 1
    return count
