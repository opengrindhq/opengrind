def min_cost(n: int, a: int, b: int) -> int:
    # Wrong on purpose: halve whenever the count is even, even when adding is cheaper.
    cost = 0
    while n > 1:
        if n % 2 == 0:
            cost += b
            n //= 2
        else:
            cost += a
            n -= 1
    return cost + a
