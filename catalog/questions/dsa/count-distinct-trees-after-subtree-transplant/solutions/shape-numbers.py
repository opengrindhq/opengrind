def count_distinct_transplants(first_parent: list[int], second_parent: list[int]) -> int:
    ids: dict[tuple[int, ...], int] = {}

    def node_id(child_ids: list[int]) -> int:
        key = tuple(sorted(child_ids))  # sorted, so child order makes no difference
        number = ids.setdefault(key, len(ids))  # a new list takes the next free number
        return number

    def children_of(parent: list[int]) -> list[list[int]]:
        return [[i for i, p in enumerate(parent) if p == v] for v in range(len(parent))]

    def subtree_id(u: int) -> int:
        return node_id([subtree_id(c) for c in kids2[u]])

    def build(v: int, leaf: int, graft: int) -> int:
        # A leaf has no children of its own, so the hung branch is its only child.
        return node_id([graft] if v == leaf else [build(c, leaf, graft) for c in kids1[v]])

    kids1 = children_of(first_parent)
    kids2 = children_of(second_parent)
    root1 = first_parent.index(-1)
    seen: set[int] = set()
    for leaf in range(len(first_parent)):
        if kids1[leaf]:
            continue
        for u in range(len(second_parent)):
            graft = subtree_id(u)
            shape = build(root1, leaf, graft)
            seen.add(shape)
    return len(seen)
