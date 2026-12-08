def delete_subtree(parents: list[int], target: int) -> list[int]:
    kept = []
    for i in range(len(parents)):
        node = i
        doomed = False
        while node != -1:
            if node == target:
                doomed = True
                break
            node = parents[node]
        if not doomed:
            kept.append(i)
    return kept
