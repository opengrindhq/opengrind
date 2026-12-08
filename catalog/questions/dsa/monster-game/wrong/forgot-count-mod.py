def count_monsters(levels: int, modulus: int) -> int:
    # Wrong on purpose: the number of monsters produced is never reduced modulo the modulus.
    counts = [0] * modulus
    counts[2] = 1
    total = 1
    for _ in range(levels - 1):
        new = [0] * modulus
        for p in range(modulus):
            if counts[p]:
                produced = min(p * p + 1, modulus)
                for q in range(produced):
                    new[q] = (new[q] + counts[p]) % modulus
        counts = new
        total = (total + sum(counts)) % modulus
    return total
