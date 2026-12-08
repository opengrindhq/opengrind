def sum_of_encrypted_int(nums: list[int]) -> int:
    total = 0
    for x in nums:
        digits = str(x)
        largest = max(digits)
        total += int(largest * len(digits))
    return total
