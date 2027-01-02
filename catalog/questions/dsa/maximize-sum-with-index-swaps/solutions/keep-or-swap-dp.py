def max_sum(arr1: list[int], arr2: list[int]) -> int:
    # best[c]: the best score so far when the last index is kept (c = 0) or swapped (c = 1).
    n = len(arr1)
    first = abs(arr1[0] - arr2[0])
    best = [first, first]
    for i in range(1, n):
        kept, swapped = best
        bottom_kept = arr2[i - 1]
        bottom_swapped = arr1[i - 1]
        gap = abs(arr1[i] - arr2[i])
        next_best = [0, 0]
        for choice in range(2):
            top = arr1[i] if choice == 0 else arr2[i]
            link_kept = abs(top - bottom_kept)
            link_swapped = abs(top - bottom_swapped)
            from_kept = kept + link_kept
            from_swapped = swapped + link_swapped
            total = max(from_kept, from_swapped) + gap
            next_best[choice] = total
        best = next_best
    result = max(best)
    return result
