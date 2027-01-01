def check_strings(s1: str, s2: str) -> bool:
    letters = list(s2)
    for i in range(len(s1)):
        wanted = s1[i]
        found = i
        while found < len(letters) and letters[found] != wanted:
            found += 2
        if found >= len(letters):
            return False
        letters[i], letters[found] = letters[found], letters[i]
    return True
