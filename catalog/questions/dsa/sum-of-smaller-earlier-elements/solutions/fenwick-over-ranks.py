def sum_smaller_earlier(resistance: list[int]) -> list[int]:
    MOD = 1000000007
    ranks = {v: i + 1 for i, v in enumerate(sorted(set(resistance)))}
    size = len(ranks)
    tree = [0] * (size + 1)
    result = []
    for x in resistance:
        r = ranks[x]
        total = 0
        i = r - 1
        while i > 0:
            total += tree[i]
            i -= i & -i
        result.append(total % MOD)
        i = r
        while i <= size:
            tree[i] = (tree[i] + x) % MOD
            i += i & -i
    return result
