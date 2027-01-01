def check_strings(s1: str, s2: str) -> bool:
    letters = list(s2)
    for i in range(len(s1)):
        wanted = s1[i]
        look = i
        while look < len(letters) and letters[look] != wanted:
            look += 2
        if look >= len(letters):
            return False
        letters[i], letters[look] = letters[look], letters[i]
    return True
