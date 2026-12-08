from bisect import bisect_left


def closest_room(rooms: list[list[int]], queries: list[list[int]]) -> list[int]:
    by_id = sorted(rooms)
    ids = [room[0] for room in by_id]
    n = len(ids)
    by_size = sorted(range(n), key=lambda i: by_id[i][1])
    # right[p] leads to the first room at or after position p that is still present;
    # left[p + 1] leads to the last room at or before position p that is still present.
    right = list(range(n + 1))
    left = list(range(n + 1))

    def find(parent: list[int], x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    answers = [-1] * len(queries)
    removed = 0
    for q in sorted(range(len(queries)), key=lambda i: queries[i][1]):
        preferred, need = queries[q]
        while removed < n and by_id[by_size[removed]][1] < need:
            p = by_size[removed]
            right[p] = p + 1
            left[p + 1] = p
            removed += 1
        pos = bisect_left(ids, preferred)
        best = None
        r = find(right, pos)
        if r < n:
            best = (ids[r] - preferred, ids[r])
        k = find(left, pos)
        if k > 0:
            dl = preferred - ids[k - 1]
            if best is None or dl <= best[0]:
                best = (dl, ids[k - 1])
        if best is not None:
            answers[q] = best[1]
    return answers
