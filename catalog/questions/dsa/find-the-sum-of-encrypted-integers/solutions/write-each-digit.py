def sum_of_encrypted_int(nums: list[int]) -> int:
    total = 0
    for x in nums:
        digits = str(x)
        largest = "0"
        for c in digits:
            if c > largest:
                largest = c
        encrypted = ""
        for c in digits:
            encrypted += largest
        total += int(encrypted)
    return total
