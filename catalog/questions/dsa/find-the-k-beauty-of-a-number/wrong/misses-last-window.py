def divisor_substrings(num: int, k: int) -> int:
    # Wrong on purpose: the loop stops one start too early, so the last piece is never tested.
    digits = str(num)
    count = 0
    for start in range(len(digits) - k):
        piece = int(digits[start:start + k])
        if piece != 0:
            remainder = num % piece
            if remainder == 0:
                count += 1
    return count
