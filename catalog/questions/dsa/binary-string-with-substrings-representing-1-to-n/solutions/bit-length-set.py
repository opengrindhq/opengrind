def query_string(s: str, n: int) -> bool:
    longest = n.bit_length()  # no number up to n is spelled with more characters than this
    found = set()
    for i, ch in enumerate(s):
        if ch != "1":
            continue
        value = 0
        for j in range(i, min(len(s), i + longest)):
            value = value * 2 + int(s[j])
            if value > n:
                break
            found.add(value)
    return len(found) == n
