def get_collision_times(cars: list[list[int]]) -> list[float]:
    # Wrong on purpose: only the car directly ahead, at its starting speed, is ever considered.
    n = len(cars)
    answer = [-1.0] * n
    for i in range(n - 1):
        p, s = cars[i]
        q, t = cars[i + 1]
        if s > t:
            answer[i] = (q - p) / (s - t)
    return answer
