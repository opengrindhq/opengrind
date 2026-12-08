def num_jewels_in_stones(jewels: str, stones: str) -> int:
    jewel_types = set(jewels)
    return sum(1 for stone in stones if stone in jewel_types)
