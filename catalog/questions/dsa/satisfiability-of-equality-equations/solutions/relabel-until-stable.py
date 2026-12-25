def equations_possible(equations: list[str]) -> bool:
    label = list(range(26))
    changed = True
    while changed:
        changed = False
        for eq in equations:
            if eq[1] != "=":
                continue
            x, y = ord(eq[0]) - 97, ord(eq[3]) - 97
            if label[x] != label[y]:
                new, old = label[x], label[y]
                label = [new if value == old else value for value in label]  # the whole group moves
                changed = True
    for eq in equations:
        if eq[1] == "!":
            x, y = ord(eq[0]) - 97, ord(eq[3]) - 97
            label_x, label_y = label[x], label[y]
            if label_x == label_y:
                return False
    return True
