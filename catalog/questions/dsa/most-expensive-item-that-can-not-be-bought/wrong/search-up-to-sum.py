def largest_unbuyable_price(first: int, second: int) -> int:
    # Wrong on purpose: only checks prices up to the sum of the two primes.
    best = 0
    for price in range(1, first + second + 1):
        reachable = any((price - k * second) % first == 0 for k in range(price // second + 1))
        if not reachable:
            best = price
    return best
