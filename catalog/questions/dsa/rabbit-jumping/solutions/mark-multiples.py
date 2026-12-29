def remaining_carrots(n: int, factors: list[int]) -> int:
    eaten = [False] * (n + 1)
    distinct = set(factors)  # a second rabbit with the same factor lands on the same carrots
    for a in distinct:
        for m in range(a, n + 1, a):
            eaten[m] = True
    left = 0
    for x in range(1, n + 1):
        if not eaten[x]:
            left += 1
    return left
