def min_operations(boxes):
    # Wrong on purpose: the loop over the balls starts at box 1, so a ball in box 0 is never counted.
    n = len(boxes)
    balls = [i for i in range(1, n) if boxes[i] == "1"]
    return [sum(abs(i - j) for j in balls) for i in range(n)]
