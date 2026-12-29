def num_ways(s):
    MOD = 10**9 + 7
    n = len(s)
    count = 0
    # cut1 is the position the first cut falls right after, and cut2 the same for the second cut.
    for cut1 in range(n - 2):
        left = s[:cut1 + 1].count("1")
        works = [cut2 for cut2 in range(cut1 + 1, n - 1)
                 if s[cut1 + 1:cut2 + 1].count("1") == left and s[cut2 + 1:].count("1") == left]
        count += len(works)
    return count % MOD
