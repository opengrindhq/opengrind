def delete_subtree(parents: list[int], target: int) -> list[int]:
    # Wrong on purpose: reads the nodes once in label order, so a node read before its parent is removed survives.
    removed = {target}
    for i in range(len(parents)):
        if parents[i] in removed:
            removed.add(i)
    return [i for i in range(len(parents)) if i not in removed]
