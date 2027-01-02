def total_items(x: int, y: int, z: int) -> int:
    paid = z // y
    free = paid // x  # only paid items earn a free one
    total = paid + free
    return total
