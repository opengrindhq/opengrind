def min_rotations(s: str) -> int:
    # Wrong on purpose: returns the shortest move without checking that it divides the length.
    n = len(s)
    border = [0] * n
    same = 0
    for i in range(1, n):
        while same > 0 and s[i] != s[same]:
            same = border[same - 1]
        if s[i] == s[same]:
            same += 1
        border[i] = same
    turns = n - border[-1]
    return turns
