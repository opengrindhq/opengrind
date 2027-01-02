import sys


def min_skips(dist, speed, hours_before):
    n = len(dist)
    # One call deeper for each road; raise the recursion limit if needed, never lower it.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), n + 100))
    # The clock is kept in units of 1/speed hour, so every reading is a whole number.
    limit = hours_before * speed
    UNREACHABLE = float("inf")

    def fewest(i, clock):
        # Fewest rests to skip from road i onwards, when the clock shows `clock` as road i starts.
        arrive = clock + dist[i]
        if i == n - 1:
            return 0 if arrive <= limit else UNREACHABLE
        best = UNREACHABLE
        for skip in range(2):
            # Rest until the next whole hour, or skip the rest and leave straight away.
            leave = arrive if skip == 1 else -(-arrive // speed) * speed
            best = min(best, skip + fewest(i + 1, leave))
        return best

    result = fewest(0, 0)
    return -1 if result == UNREACHABLE else result
