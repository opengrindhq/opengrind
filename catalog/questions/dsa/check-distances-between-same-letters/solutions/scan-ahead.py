def check_distances(s: str, distance: list[int]) -> bool:
    for i in range(len(s)):
        between = 0
        j = i + 1
        while j < len(s) and s[j] != s[i]:
            between += 1
            j += 1
        asked = distance[ord(s[i]) - ord("a")]
        if j < len(s) and between != asked:
            return False
    return True
