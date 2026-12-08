def tallest_stack(height: list[int], width: list[int], length: list[int]) -> int:
    # Wrong on purpose: each box only stands on its largest face.
    boxes = []
    for h, w, l in zip(height, width, length):
        a, b, c = sorted([h, w, l])
        boxes.append((b, c, a))
    boxes.sort(reverse=True)
    best = [0] * len(boxes)
    for i, (p, q, r) in enumerate(boxes):
        top = 0
        for j in range(i):
            if boxes[j][0] > p and boxes[j][1] > q:
                top = max(top, best[j])
        best[i] = top + r
    return max(best)
