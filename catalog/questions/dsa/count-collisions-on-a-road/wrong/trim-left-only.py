def count_collisions(directions):
    left = 0
    while left < len(directions) and directions[left] == "L":
        left += 1
    # Wrong on purpose: forgets that cars at the right end that move right never meet anything.
    middle = directions[left:]
    return len(middle) - middle.count("S")
