def second_highest_non_repeated(s: str) -> str:
    counts = [0] * 26
    for ch in s:
        counts[ord(ch) - ord('a')] += 1
    found = 0
    for i in range(25, -1, -1):
        if counts[i] == 1:
            found += 1
            if found == 2:
                return chr(ord('a') + i)
    return ""
