def find_original_array(changed: list[int]) -> list[int]:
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
            # A zero doubles to zero, so zeros must come in pairs.
            if need % 2:
                return []
            pairs = need // 2
            original += [0] * pairs
            count[0] = 0
            continue
        # The smallest unpaired copies must be originals, so each one needs a copy of its double.
        partner = 2 * value
        available = count.get(partner, 0)
        if available < need:
            return []
        count[partner] = available - need
        original += [value] * need
        count[value] = 0
    return original
