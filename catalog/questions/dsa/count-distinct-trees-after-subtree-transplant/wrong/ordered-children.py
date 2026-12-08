def count_distinct_transplants(first_parent: list[int], second_parent: list[int]) -> int:
    # Wrong on purpose: children keep their input order, so mirror-image trees count twice.
    ids: dict[tuple[int, ...], int] = {}

    def node_id(child_ids: list[int]) -> int:
        key = tuple(child_ids)
        if key not in ids:
            ids[key] = len(ids)
        return ids[key]

    def children_of(parent: list[int]) -> list[list[int]]:
        kids: list[list[int]] = [[] for _ in parent]
        for i, p in enumerate(parent):
            if p != -1:
                kids[p].append(i)
        return kids

    def subtree_id(u: int, kids: list[list[int]]) -> int:
        return node_id([subtree_id(c, kids) for c in kids[u]])

    def build(v: int, leaf: int, graft: int, kids: list[list[int]]) -> int:
        child_ids = [build(c, leaf, graft, kids) for c in kids[v]]
        if v == leaf:
            child_ids.append(graft)
        return node_id(child_ids)

    kids1 = children_of(first_parent)
    kids2 = children_of(second_parent)
    root1 = first_parent.index(-1)
    seen: set[int] = set()
    for leaf in range(len(first_parent)):
        if kids1[leaf]:
            continue
        for u in range(len(second_parent)):
            graft = subtree_id(u, kids2)
            seen.add(build(root1, leaf, graft, kids1))
    return len(seen)
