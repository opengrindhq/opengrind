def max_displacement(commands: str, flips: int) -> int:
    n = len(commands)
    taken = []
    best = 0

    def walk(i, position, flips_left):
        nonlocal best
        if i == n:
            distance = abs(position)
            best = max(best, distance)
            return
        after = n - i - 1
        for choice in ("flip", "keep"):
            owed = flips_left - 1 if choice == "flip" else flips_left
            if owed < 0 or owed > after:
                continue
            forward = (commands[i] == "S") == (choice == "keep")
            taken.append("S" if forward else "R")
            walk(i + 1, position + (1 if forward else -1), owed)
            taken.pop()

    walk(0, 0, flips)
    return best
