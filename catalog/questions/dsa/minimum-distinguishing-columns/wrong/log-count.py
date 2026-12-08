def min_distinguishing_columns(strings: list[str]) -> int:
    # Wrong on purpose: assume the count is just enough positions to give every string its own code.
    count = 0
    while 2 ** count < len(strings):
        count += 1
    return count
