def count_even_xor_triplets(a: list[int], b: list[int], c: list[int]) -> int:
    # Wrong on purpose: only counts triplets where all three values have an even number of set bits.
    def evens(values):
        return sum(1 for v in values if bin(v).count('1') % 2 == 0)
    return evens(a) * evens(b) * evens(c)
