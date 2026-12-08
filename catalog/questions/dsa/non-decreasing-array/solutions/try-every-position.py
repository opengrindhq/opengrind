def check_possibility(nums: list[int]) -> bool:
    for skip in range(len(nums)):
        rest = nums[:skip] + nums[skip + 1:]
        if all(a <= b for a, b in zip(rest, rest[1:])):
            return True
    return False
