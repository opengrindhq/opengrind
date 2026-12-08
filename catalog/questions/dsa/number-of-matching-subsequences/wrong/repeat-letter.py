from bisect import bisect_left


def num_matching_subseq(s: str, words: list[str]) -> int:
    # Wrong on purpose: searches for a position at or after the last one used, so one letter can match twice.
    positions: dict[str, list[int]] = {}
    for i, ch in enumerate(s):
        positions.setdefault(ch, []).append(i)

    count = 0
    for word in words:
        at = -1
        for ch in word:
            spots = positions.get(ch, [])
            k = bisect_left(spots, at)
            if k == len(spots):
                break
            at = spots[k]
        else:
            count += 1
    return count
