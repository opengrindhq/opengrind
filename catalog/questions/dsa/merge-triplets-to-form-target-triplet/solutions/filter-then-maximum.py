def merge_triplets(triplets: list[list[int]], target: list[int]) -> bool:
    best = [0, 0, 0]
    for t in triplets:
        # A move never lowers a number, so a triplet above the target in any spot can never be used.
        if t[0] <= target[0] and t[1] <= target[1] and t[2] <= target[2]:
            best = [max(best[0], t[0]), max(best[1], t[1]), max(best[2], t[2])]
    return best == target
