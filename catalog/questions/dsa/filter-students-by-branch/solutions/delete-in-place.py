def filter_branch(records: list[str]) -> list[str]:
    kept = list(records)
    i = 0
    while i < len(kept):
        sid, name, branch = kept[i].split(',')
        if branch == 'Foundry':
            kept[i] = f'ID: {sid}, Name: {name}, Branch: {branch}'
            i += 1
        else:
            moved = len(kept) - i - 1
            for j in range(i, i + moved):
                kept[j] = kept[j + 1]
            kept.pop()
    if not kept:
        return ['No students found in the Foundry branch.']
    return kept
