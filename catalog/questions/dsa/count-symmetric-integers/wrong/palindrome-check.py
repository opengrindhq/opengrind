def count_symmetric_integers(low: int, high: int) -> int:
    count = 0
    for num in range(low, high + 1):
        s = str(num)
        if len(s) % 2 == 0 and s == s[::-1]:
            count += 1
    return count
