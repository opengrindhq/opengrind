def closest_meeting_node(edges: list[int], node1: int, node2: int) -> int:
    n = len(edges)

    def record_trips(start: int, trips: list[int]) -> None:
        # Writes the roads from start to each city it reaches. The others keep -1.
        city, count = start, 0
        while city != -1 and trips[city] == -1:
            trips[city] = count
            city = edges[city]
            count += 1

    from1 = [-1] * n
    from2 = [-1] * n
    record_trips(node1, from1)
    record_trips(node2, from2)
    best, best_longer = -1, 0
    for city in range(n):
        if from1[city] == -1 or from2[city] == -1:
            continue
        longer = max(from1[city], from2[city])
        # Strictly smaller only, so a tie keeps the city with the smaller number.
        if best == -1 or longer < best_longer:
            best, best_longer = city, longer
    return best
