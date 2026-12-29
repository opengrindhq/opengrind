def num_ways(s):
    MOD = 10**9 + 7
    n = len(s)
    ones = []
    for i in range(n):
        if s[i] == "1":
            ones.append(i)
    k = len(ones)
    if k % 3 != 0:
        return 0
    if k == 0:
        # Any two of the n - 1 places between neighbours work.
        return (n - 1) * (n - 2) // 2 % MOD
    share = k // 3
    # Where the first piece's last one is, where the middle piece's ones start and end, and where the last piece's start.
    end1, start2 = ones[share - 1], ones[share]
    end2, start3 = ones[2 * share - 1], ones[2 * share]
    # A cut can fall right after the last one of a piece, or after any zero before the next one.
    first = start2 - end1
    second = start3 - end2
    ways = first * second % MOD
    return ways
