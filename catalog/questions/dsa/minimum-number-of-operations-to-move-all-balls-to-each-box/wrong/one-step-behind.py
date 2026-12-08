def min_operations(boxes):
    # Wrong on purpose: the ball just before the target is counted on the far side, one step too late.
    n = len(boxes)
    total = boxes.count("1")
    answer = [sum(i for i, ch in enumerate(boxes) if ch == "1")]
    left = 0
    for i in range(1, n):
        right = total - left
        answer.append(answer[-1] + left - right)
        if boxes[i - 1] == "1":
            left += 1
    return answer
