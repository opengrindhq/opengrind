def total_items(x: int, y: int, z: int) -> int:
    coins = z
    paid = free = 0
    toward = 0  # paid items since the last free one
    while coins >= y:
        coins -= y
        paid += 1
        toward += 1
        if toward == x:
            free += 1
            toward = 0
    return paid + free
