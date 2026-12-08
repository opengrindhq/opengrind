from math import comb


def kth_smallest_path(destination: list[int], k: int) -> str:
    # Wrong on purpose: counts the routes that start with H using all remaining steps, and never
    # subtracts the routes that were skipped.
    h, v = destination
    out = []
    while h + v > 0:
        if h > 0 and k <= comb(h + v, v):
            out.append("H")
            h -= 1
        else:
            out.append("V")
            v -= 1
    return "".join(out)
