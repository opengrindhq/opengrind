from collections import defaultdict


def kill_process(pid: list[int], ppid: list[int], kill: int) -> list[int]:
    children = defaultdict(list)
    for child, parent in zip(pid, ppid):
        children[parent].append(child)
    killed = []
    pile = [kill]
    while pile:
        node = pile.pop()
        killed.append(node)
        pile.extend(children[node])
    return sorted(killed)
