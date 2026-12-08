def valid_path(n, edges, source, destination):
    # Wrong on purpose: only a direct edge, or a vertex that both ends touch, is looked for.
    if source == destination:
        return True
    near_source = set()
    near_destination = set()
    for u, v in edges:
        if u == source:
            near_source.add(v)
        if v == source:
            near_source.add(u)
        if u == destination:
            near_destination.add(v)
        if v == destination:
            near_destination.add(u)
    return destination in near_source or len(near_source & near_destination) > 0
