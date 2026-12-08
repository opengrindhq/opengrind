from bisect import bisect_left, bisect_right


def maximize_win(prize_positions, k):
    xs = prize_positions

    def count(lo, hi):
        return bisect_right(xs, hi) - bisect_left(xs, lo)

    best = 0
    starts = sorted(set(xs))
    for a in starts:
        for b in starts:
            # The windows share the positions from the later start to the earlier end.
            lo, hi = max(a, b), min(a, b) + k
            shared = count(lo, hi) if lo <= hi else 0
            best = max(best, count(a, a + k) + count(b, b + k) - shared)
    return best
