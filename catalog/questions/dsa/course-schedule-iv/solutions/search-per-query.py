def check_if_prerequisite(num_courses: int, prerequisites: list[list[int]], queries: list[list[int]]) -> list[bool]:
    after = [[] for _ in range(num_courses)]
    for a, b in prerequisites:
        after[a].append(b)
    answers = []
    for u, v in queries:
        seen = {u}
        stack = [u]
        found = False
        while stack and not found:
            course = stack.pop()
            for nxt in after[course]:
                if nxt == v:
                    found = True
                    break
                if nxt not in seen:
                    seen.add(nxt)
                    stack.append(nxt)
        answers.append(found)
    return answers
