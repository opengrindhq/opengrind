def find_original_array(changed: list[int]) -> list[int]:
    # Wrong on purpose: checks that some copy of the double is left, not that there are enough copies.
    if len(changed) % 2:
        return []
    count = {}
    for x in changed:
        count[x] = count.get(x, 0) + 1
    original = []
    for value in sorted(count):
        need = count[value]
        if need == 0:
            continue
        if value == 0:
            original += [0] * (need // 2)
            count[0] = 0
            continue
        partner = 2 * value
        if count.get(partner, 0) == 0:
            return []
        count[partner] = max(0, count[partner] - need)
        original += [value] * need
        count[value] = 0
    return original
