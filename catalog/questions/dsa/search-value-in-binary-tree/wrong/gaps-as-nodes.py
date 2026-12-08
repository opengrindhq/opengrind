def contains_value(tree: list[int], x: int) -> bool:
    # Wrong on purpose: treats the -1 gap markers as nodes too.
    return x in tree
