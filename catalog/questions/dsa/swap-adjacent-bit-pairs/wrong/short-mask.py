def swap_bit_pairs(n: int) -> int:
    # Wrong on purpose: masks only reach position 16, so higher bits are lost.
    evens = n & 0xAAAA
    down = evens >> 1
    odds = n & 0x5555
    up = odds << 1
    return down | up
