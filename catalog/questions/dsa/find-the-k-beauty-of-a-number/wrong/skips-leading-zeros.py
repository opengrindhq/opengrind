def divisor_substrings(num: int, k: int) -> int:
    # Wrong on purpose: skips a piece that starts with 0, though 05 is the number 5.
    digits = str(num)
    count = 0
    for start in range(len(digits) - k + 1):
        if digits[start] == "0":
            continue
        piece = int(digits[start:start + k])
        if piece != 0:
            remainder = num % piece
            if remainder == 0:
                count += 1
    return count
