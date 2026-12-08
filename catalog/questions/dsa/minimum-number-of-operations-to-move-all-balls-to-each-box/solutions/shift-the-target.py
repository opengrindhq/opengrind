def min_operations(boxes):
    n = len(boxes)
    total = boxes.count("1")
    # Cost for box 0: every ball walks its own distance.
    answer = [sum(i for i, ch in enumerate(boxes) if ch == "1")]
    left = 0  # balls at or before the box just passed
    for i in range(1, n):
        if boxes[i - 1] == "1":
            left += 1
        right = total - left  # balls at or after box i
        # Moving the target one box right: each ball on the left takes one more step, each ball on the right one fewer.
        answer.append(answer[-1] + left - right)
    return answer
