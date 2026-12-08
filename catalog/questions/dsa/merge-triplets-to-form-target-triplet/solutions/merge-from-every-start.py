def merge_triplets(triplets: list[list[int]], target: list[int]) -> bool:
    fits = [t for t in triplets if all(t[s] <= target[s] for s in range(3))]
    answer = False
    for start in fits:
        best = list(start)
        for other in fits:
            best = [max(best[s], other[s]) for s in range(3)]
        if best == list(target):
            answer = True
    return answer
