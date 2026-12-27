def is_printable(target_grid: list[list[int]]) -> bool:
    rows, cols = len(target_grid), len(target_grid[0])
    max_colour = max(max(row) for row in target_grid)

    # The smallest rectangle that holds every cell of each colour. bottom stays -1 for a colour not in the grid.
    top, bottom = [rows] * (max_colour + 1), [-1] * (max_colour + 1)
    left, right = [cols] * (max_colour + 1), [-1] * (max_colour + 1)
    for r, row in enumerate(target_grid):
        for c, colour in enumerate(row):
            top[colour], bottom[colour] = min(top[colour], r), max(bottom[colour], r)
            left[colour], right[colour] = min(left[colour], c), max(right[colour], c)
    colours = [colour for colour in range(max_colour + 1) if bottom[colour] >= 0]

    # (under, over): over shows inside under's rectangle, so under is printed before over. Each fact once.
    arrows = []
    for under in colours:
        inside = set()
        for r in range(top[under], bottom[under] + 1):
            inside.update(target_grid[r][left[under]:right[under] + 1])
        inside.discard(under)
        for over in sorted(inside):
            arrows.append((under, over))

    after = [[] for _ in range(max_colour + 1)]  # the colours that wait for each one
    waiting_on = [0] * (max_colour + 1)  # how many colours each one still waits for
    for first, later in arrows:
        after[first].append(later)
        waiting_on[later] += 1

    # Print a colour that waits for nothing, then release the colours it held back.
    ready = [colour for colour in colours if waiting_on[colour] == 0]
    printed = 0
    while ready:
        layer = ready.pop()
        printed += 1
        for later in after[layer]:
            waiting_on[later] -= 1
            if waiting_on[later] == 0:
                ready.append(later)
    return printed == len(colours)
