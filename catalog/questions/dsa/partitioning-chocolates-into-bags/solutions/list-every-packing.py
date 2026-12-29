def count_partitions(n: int, k: int) -> int:
    MOD = 10**9 + 7
    packings = [[]]  # each packing is a list of bags
    for i in range(1, n + 1):
        grown = []
        left = n - i  # chocolates still to come
        for packing in packings:
            bags = len(packing)
            missing = k - bags
            made = []
            if missing <= left:  # the chocolates still to come can open the missing bags
                for b in range(bags):
                    joined = packing[:b] + [packing[b] + " " + str(i)] + packing[b + 1:]
                    made.append(joined)
            if missing > 0:
                made.append(packing + [str(i)])
            grown += made
            count = len(grown)
        packings = grown
    return count % MOD
