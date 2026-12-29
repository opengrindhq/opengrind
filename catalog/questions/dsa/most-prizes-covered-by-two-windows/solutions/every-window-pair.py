from bisect import bisect_left, bisect_right


def maximize_win(prize_positions, k):
    xs = prize_positions  # sorted

    def count(lo, hi):
        # Prizes at positions lo through hi. None when lo is past hi.
        return bisect_right(xs, hi) - bisect_left(xs, lo) if lo <= hi else 0

    best = 0
    starts = sorted(set(xs))
    for a in starts:
        for b in starts:
            first = count(a, a + k)
            second = count(b, b + k)
            # The windows share the positions from the later start to the earlier end.
            shared = count(max(a, b), min(a, b) + k)
            total = first + second - shared
            best = max(best, total)
    return best
