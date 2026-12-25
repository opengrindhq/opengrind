def min_operations(boxes):
    n = len(boxes)
    balls = [j for j in range(n) if boxes[j] == "1"]
    answer = []
    for i in range(n):
        # How far each ball walks to reach box i.
        walks = [abs(i - j) for j in balls]
        cost = sum(walks)
        answer.append(cost)
    return answer
