def leftmost_building_queries(heights: list[int], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: only Alice's height is used, and a meeting on Bob's own building is never considered.
    answers = []
    for a, b in queries:
        if a == b:
            answers.append(a)
            continue
        found = -1
        for j in range(max(a, b) + 1, len(heights)):
            if heights[j] > heights[a]:
                found = j
                break
        answers.append(found)
    return answers
