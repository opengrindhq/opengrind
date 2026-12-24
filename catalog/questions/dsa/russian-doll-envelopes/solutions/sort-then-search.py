def max_envelopes(envelopes: list[list[int]]) -> int:
    # Equal widths go tallest first, so an envelope can never follow one of its own width in a rising run.
    ordered = sorted(envelopes, key=lambda e: (e[0], -e[1]))
    # tails[k] is the smallest outermost height of any nest of k + 1 envelopes so far.
    tails: list[int] = []
    for w, h in ordered:
        # Binary search for the first height kept that is not smaller than h.
        lo, hi = 0, len(tails)
        while lo < hi:
            mid = (lo + hi) // 2
            if tails[mid] < h:
                lo = mid + 1
            else:
                hi = mid
        if lo == len(tails):
            tails.append(h)
        else:
            tails[lo] = h
    return len(tails)
