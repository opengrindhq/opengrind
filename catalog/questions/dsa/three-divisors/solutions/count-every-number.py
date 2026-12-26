def is_three(n):
    count = 0
    for d in range(1, n + 1):
        remainder = n % d
        if remainder == 0:
            count += 1
    return count == 3
