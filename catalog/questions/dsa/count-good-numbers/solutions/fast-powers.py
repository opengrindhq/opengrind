def count_good_numbers(n: int) -> int:
    mod = 10**9 + 7
    # Even positions are 0, 2, 4, ...; there are (n + 1) // 2 of them. The rest are odd.
    even_positions = (n + 1) // 2
    odd_positions = n // 2
    even_ways = power(5, even_positions, mod)
    odd_ways = power(4, odd_positions, mod)
    total = even_ways * odd_ways % mod
    return total


def power(base: int, exp: int, mod: int) -> int:
    # The same as Python's built-in pow(base, exp, mod), written out.
    result = 1
    left = exp
    while left > 0:
        if left % 2 == 1:
            result = result * base % mod
        base = base * base % mod
        left //= 2
    return result
