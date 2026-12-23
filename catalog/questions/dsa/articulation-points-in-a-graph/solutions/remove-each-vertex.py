def find_articulation_points(n: int, edges: list[list[int]]) -> list[int]:
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)

    def find_pieces(removed: int) -> list[list[int]]:
        left = set(range(n)) - {removed}  # vertices in no piece yet; -1 removes nothing
        found = []
        while left:
            piece = [left.pop()]
            for here in piece:  # piece grows as it is read
                for to in left & set(adj[here]):
                    left.remove(to)
                    piece.append(to)
            found.append(piece)
        return found

    before = len(find_pieces(-1))
    result = []
    for v in range(n):
        pieces = find_pieces(v)
        if len(pieces) > before:
            result.append(v)
    return result or [-1]
