def split_string(s: str) -> bool:
    n = len(s)
    for first in range(1, n):
        value = int(s[:first])
        if value == 0:
            continue
        pos, want = first, value - 1
        while want >= 0:
            if want == 0:
                # The last piece is zero, so the rest of the digits must all be zeros.
                if s[pos:].strip("0") == "":
                    return True
                break
            digits = str(want)
            # Skip the leading zeros of this piece; the digits it spells must come right after them.
            start = pos
            while start < n and s[start] == "0":
                start += 1
            if not s.startswith(digits, start):
                break
            pos = start + len(digits)
            want -= 1
            if pos == n:
                return True
    return False
