def smallest_string(s: str) -> str:
    best = None
    n = len(s)
    for start in range(n):
        here = None  # the smallest string from a run that starts here
        end = start  # where that run ends
        for stop in range(start, n):
            shifted = "".join("z" if c == "a" else chr(ord(c) - 1) for c in s[start:stop + 1])
            candidate = s[:start] + shifted + s[stop + 1:]
            if here is None or candidate < here:
                here = candidate
                end = stop
        if best is None or here < best:
            best = here
    return best
