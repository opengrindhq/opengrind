def longest_obstacle_course_at_each_position(obstacles: list[int]) -> list[int]:
    n = len(obstacles)
    length = [0] * n
    for i in range(n):
        best = 0
        for j in range(i):
            if obstacles[j] <= obstacles[i] and length[j] > best:
                best = length[j]
        length[i] = best + 1
    return length
