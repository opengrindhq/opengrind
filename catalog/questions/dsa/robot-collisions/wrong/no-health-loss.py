def survived_robots_healths(positions: list[int], healths: list[int], directions: str) -> list[int]:
    # Wrong on purpose: the robot that wins a collision keeps its full health instead of losing one.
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
                health[i] = 0
            else:
                pending.pop()
                health[top] = 0
                health[i] = 0
    return [h for h in health if h > 0]
