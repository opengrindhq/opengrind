def min_non_zero_product(p: int) -> int:
    MOD = 10**9 + 7
    largest = (1 << p) - 1
    product = largest % MOD
    # Each value below 2^(p-1) pairs with the value whose digits are all opposite to its own.
    for value in range(1, 1 << (p - 1)):
        partner = largest - value
        unchanged = value * partner
        # Swaps inside the pair keep its sum, so it can become 1 and everything else.
        low, high = 1, value + partner - 1
        lopsided = low * high
        product = product * min(unchanged, lopsided) % MOD
    return product
