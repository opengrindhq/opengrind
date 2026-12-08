from bisect import bisect_right

MOD = 10**9 + 7


def min_wasted_space(packages: list[int], boxes: list[list[int]]) -> int:
    packages = sorted(packages)
    prefix = [0]
    for p in packages:
        prefix.append(prefix[-1] + p)
    best = None
    for sizes in boxes:
        sizes = sorted(sizes)
        if sizes[-1] < packages[-1]:
            continue  # the largest package doesn't fit this supplier
        waste = 0
        start = 0  # packages before this index are already placed
        for b in sizes:
            # Packages larger than the previous box and at most b use the box b, the smallest that fits them.
            end = bisect_right(packages, b)
            waste += b * (end - start) - (prefix[end] - prefix[start])
            start = end
        best = waste if best is None else min(best, waste)
    return -1 if best is None else best % MOD
