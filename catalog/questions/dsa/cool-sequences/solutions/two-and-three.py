def cool_sequence(n: int) -> list[int]:
    if n <= 2:
        return [-1]
    if n == 3:
        return [2, 3, 25]
    pool = [x for x in range(4, 60001) if x % 2 == 0 or x % 3 == 0]
    k = n - 2
    chosen = pool[:k]
    d = (1 - sum(chosen)) % 6
    if d:
        by_residue = {}
        for x in chosen:
            by_residue.setdefault(x % 6, x)
        for y in pool[k:]:
            x = by_residue.get((y - d) % 6)
            if x is not None:
                chosen[chosen.index(x)] = y
                break
    return [2, 3] + chosen
