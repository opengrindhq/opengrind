def find_original_array(changed: list[int]) -> list[int]:
    # Wrong on purpose: keeps each value whose double appears somewhere in the list, ignoring how many copies there are.
    if len(changed) % 2:
        return []
    present = set(changed)
    return [x for x in changed if 2 * x in present]
