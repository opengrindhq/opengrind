def closest_meeting_node(edges, node1, node2):
    # Wrong on purpose: returns the first city on node1's walk that node2 also reaches.
    reach2 = set()
    city = node2
    while city != -1 and city not in reach2:
        reach2.add(city)
        city = edges[city]
    seen1 = set()
    city = node1
    while city != -1 and city not in seen1:
        if city in reach2:
            return city
        seen1.add(city)
        city = edges[city]
    return -1
