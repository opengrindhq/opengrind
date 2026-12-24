def merge_triplets(triplets: list[list[int]], target: list[int]) -> bool:
    # A move never lowers a number, so a triplet above the target in any spot can never be used.
    fits = [t for t in triplets if t[0] <= target[0] and t[1] <= target[1] and t[2] <= target[2]]
    answer = False
    for start in fits:
        best = list(start)
        for other in fits:
            best = [max(best[0], other[0]), max(best[1], other[1]), max(best[2], other[2])]
        if best == target:
            answer = True
    return answer
