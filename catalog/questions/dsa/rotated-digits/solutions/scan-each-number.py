def rotated_digits(n: int) -> int:
    turns = {"0": "0", "1": "1", "8": "8", "2": "5", "5": "2", "6": "9", "9": "6"}
    count = 0
    for x in range(1, n + 1):
        digits = str(x)
        if all(d in turns for d in digits) and any(turns[d] != d for d in digits):
            count += 1
    return count
