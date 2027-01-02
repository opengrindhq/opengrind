def sum_of_encrypted_int(nums: list[int]) -> int:
    # Wrong on purpose: adds the largest digit once per digit, instead of building a number with it in every place.
    total = 0
    for x in nums:
        digits = str(x)
        largest = max(int(d) for d in digits)
        for d in digits:
            total += largest
    return total
