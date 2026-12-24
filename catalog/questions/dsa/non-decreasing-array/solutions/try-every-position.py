def check_possibility(nums: list[int]) -> bool:
    for skip in range(len(nums)):
        rest = nums[:skip] + nums[skip + 1:]
        drop = -1
        for j in range(len(rest) - 1):
            if rest[j] > rest[j + 1]:
                drop = j
                break
        if drop == -1:
            return True
    return False
