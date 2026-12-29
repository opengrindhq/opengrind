def min_rotations(s: str) -> int:
    n = len(s)
    # border[i] is the length of the longest border of the first i + 1 letters.
    border = [0] * n
    same = 0
    for i in range(1, n):
        while same > 0 and s[i] != s[same]:
            same = border[same - 1]
        if s[i] == s[same]:
            same += 1
        border[i] = same
    turns = n - border[-1]
    return turns if n % turns == 0 else n
