def check_distances(s: str, distance: list[int]) -> bool:
    first = [-1] * 26
    for i, letter in enumerate(s):
        k = ord(letter) - ord("a")
        if first[k] == -1:
            first[k] = i
        else:
            between = i - first[k] - 1
            asked = distance[k]
            if between != asked:
                return False
    return True
