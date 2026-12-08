def count_symmetric_integers(low: int, high: int) -> int:
    count = 0
    for num in range(low, high + 1):
        s = str(num)
        half = len(s) // 2
        if half > 0 and sum(int(c) for c in s[:half]) == sum(int(c) for c in s[-half:]):
            count += 1
    return count
