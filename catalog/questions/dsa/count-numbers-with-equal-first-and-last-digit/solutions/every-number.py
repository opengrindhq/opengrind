def count_equal_ends(low: int, high: int) -> int:
    count = 0
    for x in range(low, high + 1):
        s = str(x)
        if s[0] == s[-1]:
            count += 1
    return count
