def total_items(x: int, y: int, z: int) -> int:
    # Wrong on purpose: free items count toward the next free item.
    earned = z // y
    total = earned
    while earned >= x:
        free = earned // x
        total += free
        earned = earned % x + free
    return total
