def num_jewels_in_stones(jewels: str, stones: str) -> int:
    count = 0
    for i, stone in enumerate(stones):
        for j, jewel in enumerate(jewels):
            if jewel == stone:
                count += 1
                break  # a stone counts once, so stop at its match
    return count
