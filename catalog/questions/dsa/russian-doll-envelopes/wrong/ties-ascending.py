import bisect


def max_envelopes(envelopes: list[list[int]]) -> int:
    # Wrong on purpose: equal widths are sorted by height ascending, so they can chain.
    ordered = sorted(envelopes)
    tails: list[int] = []
    for _, h in ordered:
        pos = bisect.bisect_left(tails, h)
        if pos == len(tails):
            tails.append(h)
        else:
            tails[pos] = h
    return len(tails)
