def length_after_transformations(s: str, t: int) -> int:
    MOD = 10**9 + 7
    now = list(s)
    for step in range(1, t + 1):
        after = []
        size = 0
        for i in range(len(now)):
            letter = now[i]
            if letter == "z":
                after.append("a")
                after.append("b")
            else:
                after.append(chr(ord(letter) + 1))
            size = len(after)
        # Every letter changed at once, so the new string replaces the old one whole.
        now = after
    return size % MOD
