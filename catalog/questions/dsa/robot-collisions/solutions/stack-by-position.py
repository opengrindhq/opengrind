def survived_robots_healths(positions: list[int], healths: list[int], directions: str) -> list[int]:
    health = list(healths)
    order = sorted(range(len(positions)), key=lambda i: positions[i])
    pending = []  # indices of right-moving robots still in play; the nearest one is last
    for i in order:
        if directions[i] == "R":
            pending.append(i)
            continue
        # A left-moving robot meets the nearest right-moving robots first.
        while pending and health[i] > 0:
            top = pending[-1]
            waiting, arriving = health[top], health[i]
            if waiting < arriving:
                pending.pop()
                health[top] = 0
                health[i] = arriving - 1
            elif waiting > arriving:
                health[top] = waiting - 1
                health[i] = 0
            else:
                pending.pop()
                health[top] = 0
                health[i] = 0
    return [h for h in health if h > 0]
