def merge_triplets(triplets: list[list[int]], target: list[int]) -> bool:
    # Wrong on purpose: every triplet is merged, even one that is above the target in some spot.
    best = [0, 0, 0]
    for t in triplets:
        best = [max(best[0], t[0]), max(best[1], t[1]), max(best[2], t[2])]
    return best == target
