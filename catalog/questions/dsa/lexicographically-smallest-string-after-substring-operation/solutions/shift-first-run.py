def smallest_string(s: str) -> str:
    chars = list(s)
    n = len(chars)
    start = 0
    while start < n and chars[start] == "a":
        start += 1
    if start == n:
        # Every letter is an a, so the last one is the cheapest to change, and it becomes a z.
        chars[-1] = "z"
        return "".join(chars)
    end = start
    while end < n and chars[end] != "a":
        chars[end] = chr(ord(chars[end]) - 1)
        end += 1
    return "".join(chars)
