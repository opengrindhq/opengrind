def tallest_stack(height: list[int], width: list[int], length: list[int]) -> int:
    # Wrong on purpose: each box is kept in the orientation it came in.
    boxes = [(min(w, l), max(w, l), h) for h, w, l in zip(height, width, length)]
    boxes.sort(reverse=True)
    best = [0] * len(boxes)
    for i, (p, q, r) in enumerate(boxes):
        under = 0
        for j in range(i):
            if boxes[j][0] > p and boxes[j][1] > q:
                under = max(under, best[j])
        best[i] = under + r
    return max(best)
