import bisect


def max_envelopes(envelopes: list[list[int]]) -> int:
    # Equal widths sort tallest first, so a tied envelope can never extend a run that started with its twin.
    ordered = sorted(envelopes, key=lambda e: (e[0], -e[1]))
    # tails[k] is the smallest height that ends a nest of k + 1 envelopes.
    tails: list[int] = []
    for _, h in ordered:
        pos = bisect.bisect_left(tails, h)
        if pos == len(tails):
            tails.append(h)
        else:
            tails[pos] = h
    return len(tails)
