def closest_meeting_node(edges, node1, node2):
    # Wrong on purpose: picks the shared city with the smallest total of the two trips.
    n = len(edges)

    def trips_from(start):
        trips = [-1] * n
        city, count = start, 0
        while city != -1 and trips[city] == -1:
            trips[city] = count
            city = edges[city]
            count += 1
        return trips

    from1 = trips_from(node1)
    from2 = trips_from(node2)
    best, best_total = -1, 0
    for city in range(n):
        if from1[city] == -1 or from2[city] == -1:
            continue
        total = from1[city] + from2[city]
        if best == -1 or total < best_total:
            best, best_total = city, total
    return best
