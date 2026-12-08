def min_length(s: str) -> int:
    while True:
        if "AB" in s:
            s = s.replace("AB", "", 1)
        elif "CD" in s:
            s = s.replace("CD", "", 1)
        else:
            return len(s)
