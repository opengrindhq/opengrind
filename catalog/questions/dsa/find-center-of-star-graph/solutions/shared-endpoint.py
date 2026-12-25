def find_center(edges):
    a, b = edges[0]
    c, d = edges[1]
    center = a if a == c or a == d else b
    return center
