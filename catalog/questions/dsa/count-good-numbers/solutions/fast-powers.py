def count_good_numbers(n: int) -> int:
    mod = 10**9 + 7
    # Even positions are 0, 2, 4, ...; there are (n + 1) // 2 of them. The rest are odd.
    even_positions = (n + 1) // 2
    odd_positions = n // 2
    return pow(5, even_positions, mod) * pow(4, odd_positions, mod) % mod
