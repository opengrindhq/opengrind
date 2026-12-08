def get_collision_times(cars: list[list[int]]) -> list[float]:
    n = len(cars)
    answer = [-1.0] * n
    stack = []  # candidate cars ahead, nearest on top
    for i in range(n - 1, -1, -1):
        p, s = cars[i]
        while stack:
            j = stack[-1]
            pj, sj = cars[j]
            if s <= sj:
                # Never catches this car, and anything behind it must pass this car first.
                stack.pop()
                continue
            t = (pj - p) / (s - sj)
            if answer[j] < 0 or t <= answer[j]:
                break
            # That car has merged into a slower fleet before this car arrives.
            stack.pop()
        if stack:
            j = stack[-1]
            answer[i] = (cars[j][0] - p) / (s - cars[j][1])
        stack.append(i)
    return answer
