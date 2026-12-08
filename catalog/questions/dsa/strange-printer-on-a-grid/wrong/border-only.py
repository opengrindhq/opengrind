def is_printable(target_grid: list[list[int]]) -> bool:
    # Wrong on purpose: only the outline of each colour's rectangle is checked.
    boxes = {}
    for r, row in enumerate(target_grid):
        for c, colour in enumerate(row):
            if colour in boxes:
                top, bottom, left, right = boxes[colour]
                boxes[colour] = (min(top, r), max(bottom, r), min(left, c), max(right, c))
            else:
                boxes[colour] = (r, r, c, c)

    must_follow = {colour: set() for colour in boxes}
    waiting_on = {colour: 0 for colour in boxes}
    for colour, (top, bottom, left, right) in boxes.items():
        for r in range(top, bottom + 1):
            for c in range(left, right + 1):
                if r not in (top, bottom) and c not in (left, right):
                    continue
                other = target_grid[r][c]
                if other != colour and other not in must_follow[colour]:
                    must_follow[colour].add(other)
                    waiting_on[other] += 1

    ready = [colour for colour in boxes if waiting_on[colour] == 0]
    printed = 0
    while ready:
        colour = ready.pop()
        printed += 1
        for other in must_follow[colour]:
            waiting_on[other] -= 1
            if waiting_on[other] == 0:
                ready.append(other)
    return printed == len(boxes)
