def max_unique_split(s: str) -> int:
    # Wrong on purpose: always takes the shortest unused piece, and never goes back when the rest can't be cut.
    seen = set()
    count = 0
    i = 0
    while i < len(s):
        j = i + 1
        while j <= len(s) and s[i:j] in seen:
            j += 1
        if j > len(s):
            break
        seen.add(s[i:j])
        count += 1
        i = j
    return count
