from itertools import combinations


def min_number_of_semesters(n: int, relations: list[list[int]], k: int) -> int:
    # A set of courses is one number: course c is the bit 1 << (c - 1).
    bit = {c: 1 << (c - 1) for c in range(1, n + 1)}
    need = {c: 0 for c in bit}  # the set of courses that must be finished before course c
    for before, after in relations:
        need[after] |= bit[before]
    full = (1 << n) - 1
    unreached = n + 1
    best = [unreached] * (1 << n)  # fewest semesters that finish exactly this set
    best[0] = 0
    for done in range(full):
        if best[done] == unreached:
            continue
        open_courses = [c for c in bit if not done & bit[c] and need[c] & done == need[c]]
        take = min(k, len(open_courses))  # finishing more courses never hurts, so fill the semester
        semesters = best[done] + 1
        for pick in combinations(open_courses, take):
            after = done
            for c in pick:
                after |= bit[c]
            best[after] = kept = min(best[after], semesters)
    return best[full]
