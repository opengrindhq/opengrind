def can_finish(num_courses, prerequisites):
    # Wrong on purpose: a course reached twice in one search is taken as a loop, even when both routes are fine.
    needs = [[] for _ in range(num_courses)]
    for course, prereq in prerequisites:
        needs[course].append(prereq)

    def has_cycle_from(course, seen):
        if course in seen:
            return True
        seen.add(course)
        return any(has_cycle_from(prereq, seen) for prereq in needs[course])

    return not any(has_cycle_from(course, set()) for course in range(num_courses))
