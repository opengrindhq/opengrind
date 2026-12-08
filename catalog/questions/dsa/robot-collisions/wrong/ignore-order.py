def survived_robots_healths(positions: list[int], healths: list[int], directions: str) -> list[int]:
    # Wrong on purpose: robots are handled in the order they were given, not the order they stand on the line.
    health = list(healths)
    pending = []
    for i in range(len(positions)):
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
                pending.pop()
                health[top] = 0
                health[i] = 0
    return [h for h in health if h > 0]
