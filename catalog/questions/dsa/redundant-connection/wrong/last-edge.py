def find_redundant_connection(edges: list[list[int]]) -> list[int]:
    # Wrong on purpose: assumes the last pair in the input is always on the loop.
    return edges[-1]
