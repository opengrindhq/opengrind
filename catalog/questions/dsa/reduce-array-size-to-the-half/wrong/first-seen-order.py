def min_set_size(arr: list[int]) -> int:
    # Wrong on purpose: values are taken in the order they first appear, not by how many copies they have.
    half = len(arr) // 2
    freq: dict[int, int] = {}
    for value in arr:
        freq[value] = freq.get(value, 0) + 1
    removed = 0
    chosen = 0
    for value, count in freq.items():
        if removed >= half:
            break
        removed += count
        chosen += 1
    return chosen
