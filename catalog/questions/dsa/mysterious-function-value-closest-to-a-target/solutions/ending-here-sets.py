def closest_to_target(arr: list[int], target: int) -> int:
    best = abs(arr[0] - target)
    ending_here = set()
    for x in arr:
        ending_here = {v & x for v in ending_here}
        ending_here.add(x)
        for v in ending_here:
            best = min(best, abs(v - target))
    return best
