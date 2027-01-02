def sum_of_encrypted_int(nums: list[int]) -> int:
    total = 0
    for x in nums:
        largest = 0
        ones = 0
        rest = x
        while rest > 0:
            digit = rest % 10
            rest //= 10
            largest = max(largest, digit)
            ones = ones * 10 + 1
        encrypted = largest * ones
        total += encrypted
    return total
