def num_tilings(n: int) -> int:
    MOD = 10**9 + 7
    # The counts for the three widths before `width`. An empty board has one cover: no tiles.
    three_back, two_back, one_back = 0, 0, 1
    for width in range(1, n + 1):
        if width <= 2:
            count = width  # one cover for one column, two covers for two
        else:
            count = (2 * one_back + three_back) % MOD
        three_back = two_back
        two_back = one_back
        one_back = count
    return one_back
