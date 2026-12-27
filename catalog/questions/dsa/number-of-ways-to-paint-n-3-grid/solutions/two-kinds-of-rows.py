def num_of_ways(n: int) -> int:
    MOD = 10**9 + 7
    # Paintings so far, counted by their last row: two colors (like R Y R) or three colors (like R Y G).
    two, three = 6, 6
    for row in range(2, n + 1):
        # Both new counts are worked out from the old ones before either is replaced.
        next_two = (3 * two + 2 * three) % MOD
        next_three = (2 * two + 2 * three) % MOD
        two, three = next_two, next_three
    total = (two + three) % MOD
    return total
