def count_di_permutations(s: str) -> int:
    # Wrong on purpose: the same rank counting, but the modulo is never applied.
    ways = [1]
    for c in s:
        m = len(ways)
        prefix = [0]
        for w in ways:
            prefix.append(prefix[-1] + w)
        if c == "I":
            ways = prefix
        else:
            ways = [prefix[m] - prefix[j] for j in range(m + 1)]
    return sum(ways)
