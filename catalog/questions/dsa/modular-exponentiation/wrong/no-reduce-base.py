def mod_pow(x: int, n: int, m: int) -> int:
    # Wrong on purpose: squares the base without reducing it, so it overflows 64 bits.
    def wrap(v):
        v &= (1 << 64) - 1
        return v - (1 << 64) if v >= (1 << 63) else v
    result = 1
    base = x
    while n > 0:
        if n & 1:
            result = wrap(result * base) % m
        base = wrap(base * base)
        n >>= 1
    return result % m
