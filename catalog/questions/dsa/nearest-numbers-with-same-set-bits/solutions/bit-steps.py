def nearest_same_bits(n: int) -> list[int]:
    # Next number (Gosper's hack): adding the lowest 1 moves one 1 up; low holds the 1s to put back at the right end.
    c = n & -n
    r = n + c
    changed = r ^ n
    low = (changed >> 2) // c
    nxt = r | low

    # Previous number: from the right, find the first 1 that fits below its place with all the 1s to its right.
    prev = -1
    ones = 0
    for i in range(31):
        if not (n >> i) & 1:
            continue
        ones += 1
        if ones <= i:
            high = (n >> (i + 1)) << (i + 1)
            packed = (1 << i) - (1 << (i - ones))
            prev = high | packed
            break
    return [nxt, prev]
