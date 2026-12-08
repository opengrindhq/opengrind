def equations_possible(equations: list[str]) -> bool:
    label = list(range(26))
    changed = True
    while changed:
        changed = False
        for eq in equations:
            if eq[1] != "=":
                continue
            a, b = ord(eq[0]) - 97, ord(eq[3]) - 97
            if label[a] != label[b]:
                old, new = label[b], label[a]
                label = [new if x == old else x for x in label]
                changed = True
    for eq in equations:
        if eq[1] == "!" and label[ord(eq[0]) - 97] == label[ord(eq[3]) - 97]:
            return False
    return True
