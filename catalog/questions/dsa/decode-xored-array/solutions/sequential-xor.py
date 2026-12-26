def decode(encoded: list[int], first: int) -> list[int]:
    arr = [first]
    for x in encoded:
        # x is previous ^ element, so XORing it with previous leaves element.
        previous = arr[-1]
        element = previous ^ x
        arr.append(element)
    return arr
