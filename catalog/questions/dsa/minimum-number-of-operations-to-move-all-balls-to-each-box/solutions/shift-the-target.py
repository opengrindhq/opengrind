def min_operations(boxes):
    n = len(boxes)
    total = boxes.count("1")
    # Cost for box 0: a ball in box j walks j steps.
    cost = sum(j for j in range(n) if boxes[j] == "1")
    answer = [cost]
    left = 0  # balls behind the target
    for i in range(1, n):
        if boxes[i - 1] == "1":
            left += 1
        right = total - left  # balls at box i or ahead of it
        # The target moved from box i - 1 to box i: one more step for each left ball, one fewer for each right ball.
        change = left - right
        cost += change
        answer.append(cost)
    return answer
