def num_jewels_in_stones(jewels: str, stones: str) -> int:
    return sum(1 for stone in set(stones) if stone in jewels)
