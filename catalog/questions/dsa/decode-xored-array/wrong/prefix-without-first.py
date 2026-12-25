def decode(encoded: list[int], first: int) -> list[int]:
    # Wrong: starts from 0 instead of first, so every element after the first is off by an XOR with first
    arr = [first]
    previous = 0
    for x in encoded:
        element = previous ^ x
        arr.append(element)
        previous = element
    return arr
