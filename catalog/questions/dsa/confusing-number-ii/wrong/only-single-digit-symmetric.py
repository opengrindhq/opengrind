def count_confusing_numbers(n: int) -> int:
    # Wrong on purpose: only leaves out 1 and 8, so longer numbers that turn into themselves, such as 11 and 69, are counted.
    rotate = {"0": "0", "1": "1", "6": "9", "8": "8", "9": "6"}
    count = 0
    for x in range(1, n + 1):
        text = str(x)
        can_turn = all(c in rotate for c in text)
        if can_turn and x not in (1, 8):
            count += 1
    return count
