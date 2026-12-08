def count_points(points: list[list[int]], queries: list[list[int]]) -> list[int]:
    answers = []
    for cx, cy, r in queries:
        inside = 0
        for x, y in points:
            # Wrong on purpose: a point exactly on the edge is left out.
            if (x - cx) ** 2 + (y - cy) ** 2 < r * r:
                inside += 1
        answers.append(inside)
    return answers
