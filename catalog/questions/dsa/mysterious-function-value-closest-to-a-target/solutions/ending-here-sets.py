def closest_to_target(arr: list[int], target: int) -> int:
    best = abs(arr[0] - target)
    # The different ANDs of the ranges that end at the current position.
    ending_here = set()
    for x in arr:
        candidates = [v & x for v in ending_here]  # every earlier range, longer by x
        candidates.append(x)                       # and x as a range of its own
        ending_here = set(candidates)
        gaps = [abs(v - target) for v in ending_here]
        best = min(best, min(gaps))
    return best
