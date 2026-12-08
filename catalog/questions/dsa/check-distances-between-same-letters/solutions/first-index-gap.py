def check_distances(s: str, distance: list[int]) -> bool:
    first = [-1] * 26
    for i, ch in enumerate(s):
        k = ord(ch) - ord("a")
        if first[k] == -1:
            first[k] = i
        elif i - first[k] - 1 != distance[k]:
            return False
    return True
