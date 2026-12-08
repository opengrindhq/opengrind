def rectangle_area(length: int, breadth: int) -> int:
    # Wrong on purpose: a square gets the sum of its sides instead of their product.
    if length == breadth:
        return length + breadth
    return length * breadth
