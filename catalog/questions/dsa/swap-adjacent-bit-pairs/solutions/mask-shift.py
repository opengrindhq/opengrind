def swap_bit_pairs(n: int) -> int:
    evens = n & 0xAAAAAAAA  # the bits at even positions, the rest 0
    down = evens >> 1
    odds = n & 0x55555555  # the bits at odd positions, the rest 0
    up = odds << 1
    return down | up
