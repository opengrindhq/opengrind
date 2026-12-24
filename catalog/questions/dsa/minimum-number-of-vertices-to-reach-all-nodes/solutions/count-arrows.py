def find_smallest_set_of_vertices(n: int, edges: list[list[int]]) -> list[int]:
    arrows_in = [0] * n
    for u, v in edges:
        arrows_in[v] += 1
    starts = []
    for node in range(n):
        if arrows_in[node] == 0:
            starts.append(node)
    return starts
