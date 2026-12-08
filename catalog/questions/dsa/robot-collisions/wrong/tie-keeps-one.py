def survived_robots_healths(positions: list[int], healths: list[int], directions: str) -> list[int]:
    # Wrong on purpose: on equal health only the left-moving robot is removed; the right-moving one survives.
    health = list(healths)
    order = sorted(range(len(positions)), key=lambda i: positions[i])
    pending = []
    for i in order:
        if directions[i] == "R":
            pending.append(i)
            continue
        while pending and health[i] > 0:
            top = pending[-1]
            if health[top] < health[i]:
                pending.pop()
                health[top] = 0
                health[i] -= 1
            elif health[top] > health[i]:
                health[top] -= 1
                health[i] = 0
            else:
                health[i] = 0
    return [h for h in health if h > 0]
