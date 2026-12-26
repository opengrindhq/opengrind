def divisor_substrings(num: int, k: int) -> int:
    digits = str(num)
    count = 0
    for start in range(len(digits) - k + 1):
        piece = int(digits[start:start + k])
        if piece != 0:
            remainder = num % piece
            if remainder == 0:
                count += 1
    return count
