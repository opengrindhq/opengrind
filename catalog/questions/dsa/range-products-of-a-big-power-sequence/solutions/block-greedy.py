def find_products_of_elements(queries: list[list[int]]) -> list[int]:
    def exponent_sum(count: int) -> int:
        # Sum of the exponents of the first `count` entries of the big sequence.
        used = 0  # entries held by the numbers 0 .. x-1
        exps = 0  # exponent sum of those entries
        ones = 0  # how many bits of x are set
        pos_sum = 0  # sum of the positions of those bits
        x = 0  # every number below x is passed
        # Jump over the biggest block of numbers that still fits in count, then the next size down.
        for b in range(50, -1, -1):
            size = 1 << b
            # The block is x .. x + size - 1. All its numbers have x's bits, and each of the b lower
            # bits is set in half of them.
            block_len = ones * size + b * size // 2
            if used + block_len <= count:
                half = size // 2
                low_exps = b * (b - 1) // 2  # the exponents 0 to b - 1, added up
                added = pos_sum * size + low_exps * half
                exps += added
                used += block_len
                ones += 1
                pos_sum += b
                x += size
        # What is left comes from the power list of x itself, smallest power first.
        remaining = count - used
        for bit in range(51):
            if remaining == 0:
                break
            if x >> bit & 1:
                exps += bit
                remaining -= 1
        return exps

    answer = []
    for start, end, mod in queries:
        # Every entry is a power of two, so the product is 2 raised to the sum of the exponents.
        up_to_end = exponent_sum(end + 1)
        before_start = exponent_sum(start)
        e = up_to_end - before_start
        answer.append(pow(2, e, mod))
    return answer
