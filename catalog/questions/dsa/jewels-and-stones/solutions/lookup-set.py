def num_jewels_in_stones(jewels: str, stones: str) -> int:
    count = 0
    jewel_types = set()
    for jewel in jewels:
        jewel_types.add(jewel)
    for i, stone in enumerate(stones):
        if stone in jewel_types:
            count += 1
    return count
