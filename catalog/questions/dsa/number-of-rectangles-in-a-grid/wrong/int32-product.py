def count_rectangles(rows: int, cols: int) -> int:
    # Wrong on purpose: the right closed form, but the final product is kept in a signed 32-bit integer.
    horizontal = (rows + 1) * rows // 2
    vertical = (cols + 1) * cols // 2
    product = (horizontal * vertical) & 0xFFFFFFFF
    return product - (1 << 32) if product >= (1 << 31) else product
