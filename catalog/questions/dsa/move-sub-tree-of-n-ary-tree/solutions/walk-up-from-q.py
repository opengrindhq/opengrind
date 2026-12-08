def move_subtree(parent: list[int], p: int, q: int) -> list[int]:
    result = parent[:]
    # Walk up from q; if p is on the way, q is inside p's subtree.
    inside = False
    node = q
    while node != -1:
        if node == p:
            inside = True
            break
        node = parent[node]
    if not inside:
        result[p] = q
    else:
        # q takes p's old place under p's old parent, then p hangs under q.
        result[q] = parent[p]
        result[p] = q
    return result
