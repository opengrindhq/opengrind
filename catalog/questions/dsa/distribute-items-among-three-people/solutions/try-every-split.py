def count_distributions(n: int) -> int:
    count = 0
    for a in range(1, n):
        for b in range(1, n - a):
            c = n - a - b
            top = max(a, b, c)
            if [a, b, c].count(top) == 1:
                count += 1
    return count
