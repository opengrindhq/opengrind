import bisect


def max_envelopes(envelopes: list[list[int]]) -> int:
    # Wrong on purpose: an envelope of equal height counts as fitting, so the search goes right of equal heights.
    ordered = sorted(envelopes, key=lambda e: (e[0], -e[1]))
    tails: list[int] = []
    for _, h in ordered:
        pos = bisect.bisect_right(tails, h)
        if pos == len(tails):
            tails.append(h)
        else:
            tails[pos] = h
    return len(tails)
