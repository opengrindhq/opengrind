def num_jewels_in_stones(jewels: str, stones: str) -> int:
    jewel_types = set(jewels.lower())
    return sum(1 for stone in stones.lower() if stone in jewel_types)
