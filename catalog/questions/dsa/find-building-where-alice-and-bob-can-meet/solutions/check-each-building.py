def leftmost_building_queries(heights: list[int], queries: list[list[int]]) -> list[int]:
    n = len(heights)
    answers = []
    for a, b in queries:
        answer = -1
        for j in range(n):
            reaches_a = a == j or (a < j and heights[a] < heights[j])
            reaches_b = b == j or (b < j and heights[b] < heights[j])
            if reaches_a and reaches_b:
                answer = j
                break
        answers.append(answer)
    return answers
