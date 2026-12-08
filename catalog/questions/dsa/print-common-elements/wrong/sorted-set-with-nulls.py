def print_common_elements(tree1: list[int], tree2: list[int]) -> list[int]:
    # Wrong on purpose: the -1 markers are read as node values.
    return sorted(set(tree1) & set(tree2))
