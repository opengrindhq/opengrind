def divisor_substrings(num: int, k: int) -> int:
    # Wrong on purpose: treats a run that starts with 0 as not a real run.
    digits = str(num)
    count = 0
    for start in range(len(digits) - k + 1):
        if digits[start] == "0":
            continue
        piece = int(digits[start:start + k])
        if piece != 0 and num % piece == 0:
            count += 1
    return count
