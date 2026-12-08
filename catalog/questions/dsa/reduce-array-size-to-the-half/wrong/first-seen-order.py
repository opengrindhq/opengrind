def min_set_size(arr: list[int]) -> int:
    # Wrong on purpose: values are taken in the order they first appear, not by how many copies they have.
    half = len(arr) // 2
    seen: dict[int, int] = {}
    for x in arr:
        seen[x] = seen.get(x, 0) + 1
    removed = 0
    chosen = 0
    for count in seen.values():
        if removed >= half:
            break
        removed += count
        chosen += 1
    return chosen
