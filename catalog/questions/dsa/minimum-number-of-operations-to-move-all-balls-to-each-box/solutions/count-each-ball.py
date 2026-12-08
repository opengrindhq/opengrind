def min_operations(boxes):
    n = len(boxes)
    balls = [i for i, ch in enumerate(boxes) if ch == "1"]
    # For each target box, add up how far every ball has to walk to reach it.
    return [sum(abs(i - j) for j in balls) for i in range(n)]
