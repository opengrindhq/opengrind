def filter_branch(records: list[str]) -> list[str]:
    # Wrong on purpose: the branch match ignores case.
    out = []
    for line in records:
        sid, name, branch = line.split(',')
        if branch.lower() == 'foundry':
            out.append(f'ID: {sid}, Name: {name}, Branch: {branch}')
    if not out:
        return ['No students found in the Foundry branch.']
    return out
