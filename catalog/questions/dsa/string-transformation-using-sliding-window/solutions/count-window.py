def transform_string(s: str, k: int) -> str:
    n = len(s)
    counts = [0] * 26
    end = min(k, n)
    for c in s[:end]:
        counts[ord(c) - 97] += 1
    out = []
    while len(out) < n:
        j = 0
        while counts[j] == 0:
            j += 1
        letter = chr(97 + j)
        counts[j] -= 1
        out.append(letter)
        if end < n:
            joined = s[end]
            counts[ord(joined) - 97] += 1
            end += 1
    return ''.join(out)
