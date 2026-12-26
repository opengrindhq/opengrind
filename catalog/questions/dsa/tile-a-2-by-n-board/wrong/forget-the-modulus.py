def count_tilings(n):
    two_back, one_back = 1, 1
    for width in range(2, n + 1):
        # The slip: the remainder is never taken.
        ways = one_back + two_back
        two_back = one_back
        one_back = ways
    return one_back
