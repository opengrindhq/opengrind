def min_stone_sum(piles: list[int], k: int) -> int:
    sizes = list(piles)
    for op in range(k):
        i = max(range(len(sizes)), key=sizes.__getitem__)  # the largest pile now, the first one on a tie
        size = sizes[i]
        removed = size // 2
        kept = size - removed  # an odd pile keeps the larger part
        sizes[i] = kept
    return sum(sizes)
