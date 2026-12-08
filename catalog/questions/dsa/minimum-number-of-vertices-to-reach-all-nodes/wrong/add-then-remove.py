def find_smallest_set_of_vertices(n, edges):
    # Wrong on purpose: a node taken out by one link can come back when a later link starts from it.
    starts = set()
    for u, v in edges:
        starts.add(u)
        starts.discard(v)
    return sorted(starts)
