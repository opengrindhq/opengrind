def min_rotations(s: str) -> int:
    n = len(s)
    for turns in range(1, n + 1):
        same = 0  # letters that agree, counted from the front
        while same < n and s[(same + turns) % n] == s[same]:
            same += 1
        if same == n:
            return turns
    return n
