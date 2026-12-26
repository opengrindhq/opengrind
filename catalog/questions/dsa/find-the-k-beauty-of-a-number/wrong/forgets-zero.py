def divisor_substrings(num: int, k: int) -> int:
    # Wrong on purpose: no check for a piece that reads as zero before dividing.
    digits = str(num)
    count = 0
    for start in range(len(digits) - k + 1):
        piece = int(digits[start:start + k])
        remainder = num % piece
        if remainder == 0:
            count += 1
    return count
