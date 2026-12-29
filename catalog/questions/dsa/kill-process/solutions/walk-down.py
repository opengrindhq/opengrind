def kill_process(pid: list[int], ppid: list[int], kill: int) -> list[int]:
    children = {}
    for i in range(len(pid)):
        child = pid[i]
        parent = ppid[i]
        siblings = children.setdefault(parent, [])
        siblings.append(child)
    killed = []
    pile = [kill]
    while pile:
        node = pile.pop()
        killed.append(node)
        started = children.get(node, [])
        pile.extend(started)
    return sorted(killed)
