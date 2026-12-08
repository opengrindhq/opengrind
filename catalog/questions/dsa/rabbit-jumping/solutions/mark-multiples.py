def remaining_carrots(n: int, factors: list[int]) -> int:
    eaten = [False] * (n + 1)
    for a in set(factors):
        for m in range(a, n + 1, a):
            eaten[m] = True
    return sum(1 for x in range(1, n + 1) if not eaten[x])
