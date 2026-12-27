def drop_smallest(count: list[int], residue: int, how_many: int) -> bool:
    # Remove the `how_many` smallest digits whose remainder is `residue`. False if there are too few.
    available = sum(count[d] for d in range(residue, 10, 3))
    if available < how_many:
        return False
    for d in range(residue, 10, 3):
        take = min(count[d], how_many)
        count[d] -= take
        how_many -= take
        if how_many == 0:
            break
    return True


def largest_multiple_of_three(digits: list[int]) -> str:
    count = [0] * 10
    for d in digits:
        count[d] += 1
    total = sum(digits)
    need = total % 3
    # Dropping one digit keeps more digits, so try that first.
    if need != 0 and not drop_smallest(count, need, 1) and not drop_smallest(count, 3 - need, 2):
        return ""
    kept = "".join(str(d) * count[d] for d in range(9, -1, -1))
    if not kept:
        return ""
    return "0" if kept[0] == "0" else kept
