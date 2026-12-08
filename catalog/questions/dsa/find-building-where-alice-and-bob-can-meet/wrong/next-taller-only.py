def leftmost_building_queries(heights: list[int], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: only the nearest taller building after Bob is ever tried.
    n = len(heights)
    answers = []
    for a, b in queries:
        if a > b:
            a, b = b, a
        if a == b or heights[a] < heights[b]:
            answers.append(b)
            continue
        nearest = -1
        for j in range(b + 1, n):
            if heights[j] > heights[b]:
                nearest = j
                break
        answers.append(nearest if nearest != -1 and heights[nearest] > heights[a] else -1)
    return answers
