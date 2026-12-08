def closest_meeting_node(edges: list[int], node1: int, node2: int) -> int:
    n = len(edges)

    def trips_from(start: int) -> list[int]:
        # Roads from start to each city, or -1 when the walk never gets there.
        trips = [-1] * n
        city, count = start, 0
        while city != -1 and trips[city] == -1:
            trips[city] = count
            city = edges[city]
            count += 1
        return trips

    from1 = trips_from(node1)
    from2 = trips_from(node2)
    best, best_longer = -1, 0
    for city in range(n):
        if from1[city] == -1 or from2[city] == -1:
            continue
        longer = max(from1[city], from2[city])
        # Strictly smaller only, so a tie keeps the city with the smaller number.
        if best == -1 or longer < best_longer:
            best, best_longer = city, longer
    return best
