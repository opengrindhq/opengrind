def merge_stones(stones: list[int], k: int) -> int:
    # Wrong on purpose: always merge the k neighbouring piles that are cheapest right now.
    if (len(stones) - 1) % (k - 1):
        return -1
    piles = list(stones)
    total = 0
    while len(piles) > 1:
        start = min(range(len(piles) - k + 1), key=lambda i: sum(piles[i:i + k]))
        merged = sum(piles[start:start + k])
        total += merged
        piles[start:start + k] = [merged]
    return total
