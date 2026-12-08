def assign_elements(groups: list[int], elements: list[int]) -> list[int]:
    out = []
    for g in groups:
        pick = -1
        for j, e in enumerate(elements):
            if g % e == 0:
                pick = j
                break
        out.append(pick)
    return out
