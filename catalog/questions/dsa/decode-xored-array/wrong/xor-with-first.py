def decode(encoded: list[int], first: int) -> list[int]:
    # Wrong: XORs every encoded value with first instead of the element just before the new one
    arr = [first]
    for i in range(len(encoded)):
        x = encoded[i]
        element = first ^ x
        arr.append(element)
    return arr
