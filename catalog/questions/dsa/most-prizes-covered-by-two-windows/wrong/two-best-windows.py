from bisect import bisect_left, bisect_right


def maximize_win(prize_positions, k):
    # Wrong on purpose: adds the two best single windows without checking whether they share prizes.
    xs = prize_positions
    counts = []
    for a in sorted(set(xs)):
        counts.append(bisect_right(xs, a + k) - bisect_left(xs, a))
    counts.sort(reverse=True)
    return sum(counts[:2])
