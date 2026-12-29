def min_flips(target: str) -> int:
    n = len(target)
    s = ["0"] * n
    flips = 0
    for i in range(n):
        if s[i] != target[i]:
            # Bits before i are right already, so only a flip starting at i can fix this one.
            for j in range(i, n):
                s[j] = "1" if s[j] == "0" else "0"
            flips += 1
    return flips
