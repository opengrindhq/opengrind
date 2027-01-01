def count_distinct_transplants(first_parent: list[int], second_parent: list[int]) -> int:
    def children_of(parent: list[int]) -> list[list[int]]:
        return [[i for i, p in enumerate(parent) if p == v] for v in range(len(parent))]

    # A tree is the list of its children's trees, so a leaf is an empty list.
    def branch(u: int) -> list:
        return [branch(c) for c in kids2[u]]

    def build(v: int, leaf: int, graft: list) -> list:
        # A leaf has no children of its own, so the hung branch is its only child.
        return [graft] if v == leaf else [build(c, leaf, graft) for c in kids1[v]]

    def same_shape(a: list, b: list) -> bool:
        if not a or len(a) != len(b):
            return len(a) == len(b)
        free = list(b)  # children of b that have no partner yet
        for child in a:
            partner = next((i for i, other in enumerate(free) if same_shape(child, other)), -1)
            if partner == -1:
                return False
            free.pop(partner)
        return True

    kids1 = children_of(first_parent)
    kids2 = children_of(second_parent)
    root1 = first_parent.index(-1)
    trees: list[list] = []
    for leaf in range(len(first_parent)):
        if kids1[leaf]:
            continue
        for u in range(len(second_parent)):
            trees.append(build(root1, leaf, branch(u)))

    kept: list[list] = []
    for tree in trees:
        match = next((i for i, other in enumerate(kept) if same_shape(tree, other)), -1)
        if match == -1:  # a new shape
            match = len(kept)
            kept.append(tree)
    return len(kept)
