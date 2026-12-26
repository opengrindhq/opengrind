def count_tilings(n):
    MOD = 10**9 + 7
    # The slip: a horizontal pair can cross from one block of two columns into the next.
    return pow(2, n // 2, MOD)
