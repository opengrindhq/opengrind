def check_distances(s: str, distance: list[int]) -> bool:
    # Wrong on purpose: compares the plain index gap, one more than the letters between the copies.
    first = [-1] * 26
    for i, ch in enumerate(s):
        k = ord(ch) - ord("a")
        if first[k] == -1:
            first[k] = i
        elif i - first[k] != distance[k]:
            return False
    return True
