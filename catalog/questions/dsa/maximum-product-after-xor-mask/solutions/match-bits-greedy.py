def maximum_xor_product(a: int, b: int, n: int) -> int:
    mod = 10**9 + 7
    mask = 0
    # Bits at or above n can't change, so they already set how far apart the two results start.
    gap = ((a >> n) << n) - ((b >> n) << n)
    for i in range(n - 1, -1, -1):
        bit_a = (a >> i) & 1
        bit_b = (b >> i) & 1
        if bit_a == bit_b:
            # Both results get a 1 here, which raises their sum and leaves the gap alone.
            mask |= (1 - bit_a) << i
        elif gap > 0:
            # The first result is ahead, so the 1 goes to the second.
            mask |= (1 - bit_b) << i
            gap -= 1 << i
        else:
            mask |= (1 - bit_a) << i
            gap += 1 << i
    return ((a ^ mask) * (b ^ mask)) % mod
