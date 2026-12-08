def count_even_xor_triplets(a: list[int], b: list[int], c: list[int]) -> int:
    def parity_counts(values):
        counts = [0, 0]
        for v in values:
            counts[bin(v).count('1') % 2] += 1
        return counts
    pa, pb, pc = parity_counts(a), parity_counts(b), parity_counts(c)
    total = 0
    for x in (0, 1):
        for y in (0, 1):
            for z in (0, 1):
                if (x + y + z) % 2 == 0:
                    total += pa[x] * pb[y] * pc[z]
    return total
