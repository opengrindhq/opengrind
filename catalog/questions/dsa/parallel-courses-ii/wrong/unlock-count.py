def min_number_of_semesters(n: int, relations: list[list[int]], k: int) -> int:
    # Wrong on purpose: each semester takes the open courses that unlock the most others. A course that unlocks
    # nothing can then take a slot while a course that opens a chain of others waits.
    needs = [set() for _ in range(n + 1)]
    unlocks = [0] * (n + 1)
    for before, after in relations:
        needs[after].add(before)
        unlocks[before] += 1
    done = set()
    semesters = 0
    while len(done) < n:
        open_courses = [c for c in range(1, n + 1) if c not in done and needs[c] <= done]
        open_courses.sort(key=lambda c: (-unlocks[c], c))
        taken = open_courses[:k]
        done.update(taken)
        semesters += 1
    return semesters
