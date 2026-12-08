def max_height(cuboids):
    # Sorting each box's sides makes every turn of a box one fixed triple, smallest side first.
    boxes = sorted((tuple(sorted(box)) for box in cuboids), reverse=True)
    best = []  # best[i]: the tallest stack with boxes[i] on top
    for i, (a, b, c) in enumerate(boxes):
        under = 0
        for j in range(i):
            aj, bj, cj = boxes[j]
            if aj >= a and bj >= b and cj >= c:
                under = max(under, best[j])
        best.append(under + c)
    return max(best)
