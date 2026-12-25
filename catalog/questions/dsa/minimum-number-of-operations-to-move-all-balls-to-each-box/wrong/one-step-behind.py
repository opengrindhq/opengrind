def min_operations(boxes):
    # Wrong on purpose: the ball just behind the target is counted on the far side, one step too late.
    n = len(boxes)
    total = boxes.count("1")
    cost = sum(j for j in range(n) if boxes[j] == "1")
    answer = [cost]
    left = 0
    for i in range(1, n):
        right = total - left
        change = left - right
        cost += change
        answer.append(cost)
        if boxes[i - 1] == "1":
            left += 1
    return answer
