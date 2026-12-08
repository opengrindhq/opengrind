def product_queries(n: int, queries: list[list[int]]) -> list[int]:
    MOD = 10**9 + 7
    # Bit i of n is set exactly when 2^i is one of the powers, and they come out in increasing order.
    exponents = [i for i in range(n.bit_length()) if (n >> i) & 1]
    # totals[k] is the sum of the exponents of the first k powers.
    totals = [0]
    for e in exponents:
        totals.append(totals[-1] + e)
    return [pow(2, totals[right + 1] - totals[left], MOD) for left, right in queries]
