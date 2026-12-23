def is_match(s: str, p: str) -> bool:
    def match_from(i: int, j: int) -> bool:
        # Plain characters and question marks are matched one at a time; each star tries every place it could stop.
        while j < len(p) and p[j] != "*":
            if i < len(s) and (p[j] == "?" or p[j] == s[i]):
                i += 1
                j += 1
            else:
                return False
        if j == len(p):
            return i == len(s)
        for stop in range(i, len(s) + 1):
            # The star takes the text from i up to, not including, stop.
            matched = match_from(stop, j + 1)
            if matched:
                return True
        return False

    return match_from(0, 0)
