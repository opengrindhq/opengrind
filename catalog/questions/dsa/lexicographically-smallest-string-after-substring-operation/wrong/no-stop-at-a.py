def smallest_string(s: str) -> str:
    # Wrong on purpose: lowers every letter from the first non-a to the end, so an a on the way becomes z.
    chars = list(s)
    n = len(chars)
    start = 0
    while start < n and chars[start] == "a":
        start += 1
    if start == n:
        chars[-1] = "z"
        return "".join(chars)
    for i in range(start, n):
        chars[i] = "z" if chars[i] == "a" else chr(ord(chars[i]) - 1)
    return "".join(chars)
