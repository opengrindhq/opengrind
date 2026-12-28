def ways_to_make_fair(nums: list[int]) -> int:
    count = 0
    for skip in range(len(nums)):
        rest = nums[:skip] + nums[skip + 1:]
        even_sum = sum(rest[0::2])
        odd_sum = sum(rest[1::2])
        if even_sum == odd_sum:
            count += 1
    return count
