def can_be_increasing(nums):
    for skip in range(len(nums)):
        rest = nums[:skip] + nums[skip + 1:]
        if all(rest[j - 1] < rest[j] for j in range(1, len(rest))):
            return True
    return False
