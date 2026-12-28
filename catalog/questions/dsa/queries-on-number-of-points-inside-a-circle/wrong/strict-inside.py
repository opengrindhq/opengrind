def count_points(points: list[list[int]], queries: list[list[int]]) -> list[int]:
    answers = []
    for cx, cy, r in queries:
        limit = r * r
        inside = 0
        for x, y in points:
            dx = x - cx
            dy = y - cy
            squared = dx * dx + dy * dy
            # Wrong on purpose: a point exactly on the edge is left out.
            if squared < limit:
                inside += 1
        answers.append(inside)
    return answers
