def min_time_to_visit_all_points(points: list[list[int]]) -> int:
    total = 0
    x, y = points[0]
    for i in range(1, len(points)):
        goal_x, goal_y = points[i]
        dx = abs(goal_x - x)
        dy = abs(goal_y - y)
        while dx > 0 or dy > 0:
            if dx > 0:
                x += 1 if goal_x > x else -1
                dx -= 1
            if dy > 0:
                y += 1 if goal_y > y else -1
                dy -= 1
            total += 1
    return total
