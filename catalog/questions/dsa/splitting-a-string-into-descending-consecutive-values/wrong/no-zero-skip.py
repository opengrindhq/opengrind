def split_string(s: str) -> bool:
    # Wrong on purpose: looks for each piece's digits right where the piece starts, so leading zeros break the match.
    n = len(s)
    for first in range(1, n):
        value = int(s[:first])
        pos, want = first, value - 1
        while want >= 0:
            if want == 0:
                if s[pos:].strip("0") == "":
                    return True
                break
            digits = str(want)
            if not s.startswith(digits, pos):
                break
            pos += len(digits)
            want -= 1
            if pos == n:
                return True
    return False
