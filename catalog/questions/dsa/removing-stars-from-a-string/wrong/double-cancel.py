def remove_stars(s):
    drop = set()
    for i, ch in enumerate(s):
        if ch == "*":
            j = i - 1
            while j >= 0 and s[j] == "*":
                j -= 1
            if j >= 0:
                drop.add(j)
    return "".join(ch for i, ch in enumerate(s) if i not in drop and ch != "*")
