def can_finish(num_courses, prerequisites):
    unlocks = [[] for _ in range(num_courses)]
    for course, needed in prerequisites:
        unlocks[needed].append(course)
    for start in range(num_courses):
        seen = set()
        stack = list(unlocks[start])
        while stack:
            course = stack.pop()
            if course == start:
                return False  # the search came back round to where it began
            if course not in seen:
                seen.add(course)
                stack.extend(unlocks[course])
    return True
