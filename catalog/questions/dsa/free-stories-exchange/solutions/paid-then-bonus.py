def total_items(x: int, y: int, z: int) -> int:
    paid = z // y
    return paid + paid // x
