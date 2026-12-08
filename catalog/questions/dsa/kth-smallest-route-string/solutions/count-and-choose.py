from math import comb


def kth_smallest_path(destination: list[int], k: int) -> str:
    h, v = destination
    out = []
    while h + v > 0:
        # Routes that start with H still have h - 1 right steps and v down steps to arrange.
        if h > 0 and k <= comb(h - 1 + v, v):
            out.append("H")
            h -= 1
        else:
            if h > 0:
                k -= comb(h - 1 + v, v)
            out.append("V")
            v -= 1
    return "".join(out)
