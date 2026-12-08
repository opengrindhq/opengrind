def is_match(s: str, p: str) -> bool:
    def match_from(i: int, j: int) -> bool:
        # Plain characters and question marks are matched one at a time; each star tries every length it could take.
        while j < len(p) and p[j] != "*":
            if i < len(s) and (p[j] == "?" or p[j] == s[i]):
                i += 1
                j += 1
            else:
                return False
        if j == len(p):
            return i == len(s)
        return any(match_from(k, j + 1) for k in range(i, len(s) + 1))

    return match_from(0, 0)
