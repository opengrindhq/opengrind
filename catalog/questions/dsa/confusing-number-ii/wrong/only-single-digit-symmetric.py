def count_confusing_numbers(n: int) -> int:
    # Wrong on purpose: only leaves out the single digits 1 and 8, so longer numbers that read the same are counted.
    rotate = {"0": "0", "1": "1", "6": "9", "8": "8", "9": "6"}
    count = 0
    for x in range(1, n + 1):
        text = str(x)
        if all(c in rotate for c in text) and x not in (1, 8):
            count += 1
    return count
