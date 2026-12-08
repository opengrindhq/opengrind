def closest_to_target(arr: list[int], target: int) -> int:
    # Wrong on purpose: ranges are measured only once they have two or more values, so a single value never counts.
    best = 10 ** 18
    ending_here = set()
    for x in arr:
        extended = {v & x for v in ending_here}
        for v in extended:
            best = min(best, abs(v - target))
        ending_here = extended | {x}
    return best
