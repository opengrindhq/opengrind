def kill_process(pid: list[int], ppid: list[int], kill: int) -> list[int]:
    # Wrong on purpose: kills the target and its direct children only.
    killed = [kill]
    for child, parent in zip(pid, ppid):
        if parent == kill:
            killed.append(child)
    return sorted(killed)
