from math import gcd


def min_operations(values: list[int]) -> int:
    g = 0
    for v in values:
        g = gcd(g, v)
    if g > 1:
        return 0
    n = len(values)
    work = list(values)
    operations = 0
    for i in range(n):
        while work[i] % 2 != 0:
            left = min(i, n - 2)  # the last value has no right neighbour
            a, b = work[left], work[left + 1]
            difference, total = a - b, a + b
            work[left], work[left + 1] = difference, total
            operations += 1
    return operations
