def smallest_string(s: str) -> str:
    # Wrong on purpose: returns the string unchanged when every letter is an a.
    chars = list(s)
    n = len(chars)
    start = 0
    while start < n and chars[start] == "a":
        start += 1
    if start == n:
        return s
    end = start
    while end < n and chars[end] != "a":
        chars[end] = chr(ord(chars[end]) - 1)
        end += 1
    return "".join(chars)
