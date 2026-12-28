def sum_smaller_earlier(resistance: list[int]) -> list[int]:
    MOD = 1_000_000_007
    rank_of = {v: k + 1 for k, v in enumerate(sorted(set(resistance)))}
    size = len(rank_of)
    tree = [0] * (size + 1)  # tree[i]: the sum stored in block i; block 0 is not used
    result = []
    for x in resistance:
        rank = rank_of[x]
        total = 0
        i = rank - 1
        while i > 0:
            total += tree[i]
            i -= i & -i
        result.append(total % MOD)
        i = rank
        while i <= size:
            tree[i] = (tree[i] + x) % MOD
            i += i & -i
    return result
