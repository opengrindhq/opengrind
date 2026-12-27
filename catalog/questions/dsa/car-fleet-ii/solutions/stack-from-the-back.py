def get_collision_times(cars: list[list[int]]) -> list[float]:
    n = len(cars)
    answer = [-1.0] * n
    stack = []  # cars ahead still worth asking, nearest on top
    for i in range(n - 1, -1, -1):
        position, speed = cars[i]
        while stack:
            j = stack[-1]
            gap = cars[j][0] - position
            faster = speed - cars[j][1]
            if faster > 0:
                t = gap / faster
                if answer[j] < 0 or t <= answer[j]:
                    answer[i] = t
                    break
            # Car i never reaches car j, or car j has joined another car by then.
            stack.pop()
        stack.append(i)
    return answer
