def kill_process(pid: list[int], ppid: list[int], kill: int) -> list[int]:
    killed = []
    pile = [kill]
    while pile:
        node = pile.pop()
        killed.append(node)
        # Read the whole list again to find the processes this one started.
        started = []
        for child, parent in zip(pid, ppid):
            if parent == node:
                started.append(child)
        pile.extend(started)
    return sorted(killed)
