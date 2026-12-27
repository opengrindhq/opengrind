from bisect import bisect_left


def closest_room(rooms: list[list[int]], queries: list[list[int]]) -> list[int]:
    by_id = sorted(rooms)
    ids = [room[0] for room in by_id]
    n = len(ids)
    by_size = sorted(range(n), key=lambda i: by_id[i][1])
    # Gap g is the place just before room g; gap n is past the last room.
    # right[g] leads to the first gap at or after g with a room still present on its right, or to n.
    # left[g] leads to the last gap at or before g with a room still present on its left, or to 0.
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
            dr = ids[r] - preferred
            best = (dr, ids[r])
        k = find(left, pos)
        if k > 0:
            dl = preferred - ids[k - 1]
            if best is None or dl <= best[0]:
                best = (dl, ids[k - 1])
        answer = -1 if best is None else best[1]
        answers[q] = answer
    return answers
