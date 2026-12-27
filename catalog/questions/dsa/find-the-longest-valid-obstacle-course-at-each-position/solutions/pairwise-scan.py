def longest_obstacle_course_at_each_position(obstacles: list[int]) -> list[int]:
    n = len(obstacles)
    # length[i]: the longest course that ends at position i.
    length = [0] * n
    for i in range(n):
        best = 0
        for j in range(i):
            # Only an obstacle that is no taller can come just before this one.
            if obstacles[j] <= obstacles[i]:
                best = max(best, length[j])
        length[i] = best + 1
    return length
