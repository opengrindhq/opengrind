from math import comb


def kth_smallest_path(destination: list[int], k: int) -> str:
    h, v = destination
    rest = k  # the position of our route among the open routes
    out = []
    while h + v > 0:
        # The block: open routes with H next. After that H, h - 1 right steps and v down steps are left.
        block = comb(h - 1 + v, v) if h > 0 else 0
        if rest <= block:
            out.append("H")
            h -= 1
        else:
            rest -= block
            out.append("V")
            v -= 1
    return "".join(out)
