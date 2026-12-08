def find_smallest_set_of_vertices(n: int, edges: list[list[int]]) -> list[int]:
    arrows_in = [0] * n
    for _, to in edges:
        arrows_in[to] += 1
    return [v for v in range(n) if arrows_in[v] == 0]
