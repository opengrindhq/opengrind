def kill_process(pid: list[int], ppid: list[int], kill: int) -> list[int]:
    # Wrong on purpose: reads the lists once, so it needs every parent to come before its children.
    killed = {kill}
    for child, parent in zip(pid, ppid):
        if parent in killed:
            killed.add(child)
    return sorted(killed)
