def find_products_of_elements(queries: list[list[int]]) -> list[int]:
    def exponent_sum(count: int) -> int:
        # Sum of the exponents of the first `count` entries. Every entry is a power of two, so a
        # range's product is 2 raised to the sum of its exponents.
        x = 0  # the number whose block the entry at `count` falls in
        used = 0  # entries contributed by the numbers 0 .. x-1
        exps = 0  # exponent sum of those entries
        ones = 0  # set bits of x
        pos_sum = 0  # sum of the positions of the set bits of x
        # Greedily set bits from the top while the entries of 0 .. x-1 still fit in count.
        for b in range(50, -1, -1):
            half = (1 << b) >> 1
            # Numbers x .. x + 2^b - 1 have x's bits above b and bit b clear, so each carries
            # x's set bits plus any of the b lower bits.
            block_len = (ones << b) + b * half
            if used + block_len <= count:
                exps += (pos_sum << b) + half * (b * (b - 1) // 2)
                used += block_len
                x |= 1 << b
                ones += 1
                pos_sum += b
        # The rest comes from the power list of x itself, smallest power first.
        remaining = count - used
        for b in range(51):
            if remaining == 0:
                break
            if x >> b & 1:
                exps += b
                remaining -= 1
        return exps

    answer = []
    for start, end, mod in queries:
        e = exponent_sum(end + 1) - exponent_sum(start)
        answer.append(pow(2, e, mod))
    return answer
