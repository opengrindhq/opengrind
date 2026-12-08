def contains_value(tree: list[int], x: int) -> bool:
    if x == -1:
        return False
    for v in tree:
        if v == x:
            return True
    return False
