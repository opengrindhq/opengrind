from itertools import combinations


def min_number_of_semesters(n: int, relations: list[list[int]], k: int) -> int:
    # need[c] holds, one bit each, the courses that must be finished before course c + 1.
    need = [0] * n
    for before, after in relations:
        need[after - 1] |= 1 << (before - 1)
    full = (1 << n) - 1
    unreached = n + 1
    best = [unreached] * (1 << n)  # fewest semesters that finish exactly the courses in the mask
    best[0] = 0
    for done in range(1 << n):
        here = best[done]
        if here == unreached:
            continue
        free = [1 << c for c in range(n) if not done >> c & 1 and need[c] & done == need[c]]
        # Finishing more courses never hurts later, so a semester takes as many open courses as it allows.
        for pick in combinations(free, min(k, len(free))):
            after = done + sum(pick)
            if here + 1 < best[after]:
                best[after] = here + 1
    return best[full]
