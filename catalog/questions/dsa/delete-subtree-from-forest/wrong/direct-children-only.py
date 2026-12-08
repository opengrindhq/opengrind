def delete_subtree(parents: list[int], target: int) -> list[int]:
    # Wrong on purpose: removes the target and its children, but not the nodes further down the branch.
    doomed = {target} | {i for i, p in enumerate(parents) if p == target}
    return [i for i in range(len(parents)) if i not in doomed]
