"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_walk(rng):
    # 100 legal moves on the largest grid: at each step pick one of the moves that keep the snake inside.
    row, col = 0, 0
    commands = []
    for _ in range(100):
        options = []
        if row > 0:
            options.append("UP")
        if row < 9:
            options.append("DOWN")
        if col > 0:
            options.append("LEFT")
        if col < 9:
            options.append("RIGHT")
        move = options[rng.int(0, len(options) - 1)]
        if move == "UP":
            row -= 1
        elif move == "DOWN":
            row += 1
        elif move == "LEFT":
            col -= 1
        else:
            col += 1
        commands.append(move)
    return {"n": 10, "commands": commands}


def wiggle(rng):
    # Right and left in turn, a hundred moves: every command is repeated many times.
    return {"n": 10, "commands": ["RIGHT", "LEFT"] * 50}
