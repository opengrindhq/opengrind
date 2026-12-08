def closest_meeting_node(edges: list[int], node1: int, node2: int) -> int:
    n = len(edges)

    def roads_to(start: int, goal: int) -> int:
        # Roads from start to goal, or -1 when the walk never reaches goal.
        city = start
        for count in range(n):
            if city == goal:
                return count
            city = edges[city]
            if city == -1:
                break
        return -1

    best, best_longer = -1, 0
    for city in range(n):
        a = roads_to(node1, city)
        b = roads_to(node2, city)
        if a == -1 or b == -1:
            continue
        longer = max(a, b)
        if best == -1 or longer < best_longer:
            best, best_longer = city, longer
    return best
