from bisect import bisect_right

MOD = 10**9 + 7


def min_wasted_space(packages: list[int], boxes: list[list[int]]) -> int:
    packages = sorted(packages)
    prefix = [0]  # prefix[i]: the total size of the first i packages
    for p in packages:
        prefix.append(prefix[-1] + p)
    best = None
    for sizes in boxes:
        sizes = sorted(sizes)
        largest = sizes[-1]
        if largest < packages[-1]:
            continue  # the largest package doesn't fit this supplier
        waste = 0
        start = 0  # packages before this index already have a box
        for box in sizes:
            # Packages above the last size and up to this one take this box, the smallest that fits them.
            end = bisect_right(packages, box)
            count = end - start
            room = box * count
            packed = prefix[end] - prefix[start]
            gap = room - packed
            waste += gap
            start = end
        best = waste if best is None else min(best, waste)
    return -1 if best is None else best % MOD
