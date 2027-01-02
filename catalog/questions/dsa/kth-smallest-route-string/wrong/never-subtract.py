from math import comb


def kth_smallest_path(destination: list[int], k: int) -> str:
    # Wrong on purpose: the block counts every open route, those with V next too, and k never drops
    # by the routes that were skipped.
    h, v = destination
    out = []
    while h + v > 0:
        block = comb(h + v, v)
        if h > 0 and k <= block:
            out.append("H")
            h -= 1
        else:
            out.append("V")
            v -= 1
    return "".join(out)
