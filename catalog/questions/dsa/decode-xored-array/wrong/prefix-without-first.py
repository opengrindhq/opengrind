def decode(encoded: list[int], first: int) -> list[int]:
    # Wrong: Computes prefix XOR of encoded without factoring first into subsequent elements
    res = [first]
    cur = 0
    for x in encoded:
        cur ^= x
        res.append(cur)
    return res
