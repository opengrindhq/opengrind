def is_printable(target_grid: list[list[int]]) -> bool:
    # Wrong on purpose: only the outline of each colour's rectangle is checked.
    max_colour = max(max(row) for row in target_grid)
    colours = sorted({colour for row in target_grid for colour in row})

    arrows = []
    for under in colours:
        in_rows = [r for r, row in enumerate(target_grid) if under in row]
        in_cols = [c for row in target_grid for c, colour in enumerate(row) if colour == under]
        top, bottom, left, right = in_rows[0], in_rows[-1], min(in_cols), max(in_cols)
        inside = set()
        for r in range(top, bottom + 1):
            cells = target_grid[r][left:right + 1]
            inside.update(cells if r in (top, bottom) else [cells[0], cells[-1]])
        inside.discard(under)
        for over in sorted(inside):
            arrows.append((under, over))

    after = [[] for _ in range(max_colour + 1)]
    waiting_on = [0] * (max_colour + 1)
    for first, later in arrows:
        after[first].append(later)
        waiting_on[later] += 1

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
