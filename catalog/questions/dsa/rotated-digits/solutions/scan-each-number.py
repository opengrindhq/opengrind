def rotated_digits(n: int) -> int:
    turns = {"0": "0", "1": "1", "8": "8", "2": "5", "5": "2", "6": "9", "9": "6"}
    count = 0
    for x in range(1, n + 1):
        digits = str(x)
        valid = all(d in turns for d in digits)  # no 3, 4 or 7
        changed = valid and any(turns[d] != d for d in digits)  # a 2, 5, 6 or 9
        if valid and changed:
            count += 1
    return count
