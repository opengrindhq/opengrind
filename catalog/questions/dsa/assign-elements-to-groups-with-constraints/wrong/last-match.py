def assign_elements(groups: list[int], elements: list[int]) -> list[int]:
    # Wrong on purpose: keeps overwriting the pick, so the last fitting element wins.
    out = []
    for g in groups:
        pick = -1
        for j, e in enumerate(elements):
            if g % e == 0:
                pick = j
        out.append(pick)
    return out
