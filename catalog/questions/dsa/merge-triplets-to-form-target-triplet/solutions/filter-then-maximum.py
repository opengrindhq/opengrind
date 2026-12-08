def merge_triplets(triplets: list[list[int]], target: list[int]) -> bool:
    best = [0, 0, 0]
    for a, b, c in triplets:
        # A move never lowers a number, so a triplet above the target in any spot can never be used.
        if a <= target[0] and b <= target[1] and c <= target[2]:
            best = [max(best[0], a), max(best[1], b), max(best[2], c)]
    return best == list(target)
