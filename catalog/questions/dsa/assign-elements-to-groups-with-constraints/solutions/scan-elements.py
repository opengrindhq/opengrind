def assign_elements(groups: list[int], elements: list[int]) -> list[int]:
    # out[i]: -1 until an element fits group i
    out = [-1] * len(groups)
    for i, g in enumerate(groups):
        for j, e in enumerate(elements):
            rest = g % e
            if rest == 0:
                out[i] = j
                break
    return out
