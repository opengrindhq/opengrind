def count_monsters(levels: int, modulus: int) -> int:
    counts = [0] * modulus  # monsters of each power in the level before
    counts[2] = 1
    total = 1
    for level in range(2, levels + 1):
        following = [0] * modulus  # monsters of each power in this level
        for p in range(modulus):
            if counts[p]:
                produced = (p * p + 1) % modulus
                for q in range(produced):
                    following[q] = (following[q] + counts[p]) % modulus
                made = counts[p] * produced
                total = (total + made) % modulus
        counts = following
    return total
