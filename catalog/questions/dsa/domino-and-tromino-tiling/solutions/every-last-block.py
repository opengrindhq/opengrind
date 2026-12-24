def num_tilings(n: int) -> int:
    MOD = 10**9 + 7
    # counts[w] is how many covers a board w columns wide has. An empty board has one: no tiles.
    counts = [1]
    for width in range(1, n + 1):
        # shares[left] is how many covers have their last block starting after `left` columns.
        shares = []
        total = 0
        for left in range(width):
            block = width - left
            ways = 1 if block <= 2 else 2
            shares.append(ways * counts[left])
            total = (total + shares[left]) % MOD
        counts.append(total)
    return counts[n]
