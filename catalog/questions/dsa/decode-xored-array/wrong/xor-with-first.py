def decode(encoded: list[int], first: int) -> list[int]:
    # Wrong: XORs every encoded value with the first element instead of the previous element
    res = [first]
    for x in encoded:
        res.append(first ^ x)
    return res
