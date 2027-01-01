def count_even_xor_triplets(a: list[int], b: list[int], c: list[int]) -> int:
    def parity_counts(values):
        counts = [0, 0]
        for v in values:
            ones = bin(v).count("1")
            counts[ones % 2] += 1
        return counts

    pa = parity_counts(a)
    pb = parity_counts(b)
    pc = parity_counts(c)
    total = 0
    for x in (0, 1):
        for y in (0, 1):
            for z in (0, 1):
                odds = x + y + z
                group = pa[x] * pb[y] * pc[z]
                if odds % 2 == 0:
                    total += group
    return total
