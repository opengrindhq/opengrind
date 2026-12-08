from bisect import bisect_right

MOD = 10**9 + 7


def min_wasted_space(packages: list[int], boxes: list[list[int]]) -> int:
    # Wrong on purpose: never checks that the largest package fits, so packages too big for a
    # supplier are quietly left out of its total.
    packages = sorted(packages)
    prefix = [0]
    for p in packages:
        prefix.append(prefix[-1] + p)
    best = None
    for sizes in boxes:
        sizes = sorted(sizes)
        waste = 0
        start = 0
        for b in sizes:
            end = bisect_right(packages, b)
            waste += b * (end - start) - (prefix[end] - prefix[start])
            start = end
        best = waste if best is None else min(best, waste)
    return -1 if best is None else best % MOD
