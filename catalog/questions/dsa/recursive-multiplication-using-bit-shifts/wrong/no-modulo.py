def multiply_mod(m: int, n: int) -> int:
    # Wrong on purpose: the shift-and-add recursion, but the modulo is never applied.
    def go(a: int, b: int) -> int:
        if b == 0:
            return 0
        rest = go(a * 2, b >> 1)
        return rest + a if b & 1 else rest

    return go(m, n)
