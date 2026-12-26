def count_symmetric_integers(low: int, high: int) -> int:
    count = 0
    for num in range(low, high + 1):
        s = str(num)
        if len(s) % 2 == 0:
            half = len(s) // 2
            first_sum = sum(int(c) for c in s[:half])
            second_sum = sum(int(c) for c in s[half:])
            if first_sum == second_sum:
                count += 1
    return count
