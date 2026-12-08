def find_center(edges):
    a, b = edges[0]
    c, d = edges[1]
    return a if a in (c, d) else b
