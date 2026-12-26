def can_split(s: str) -> bool:
    n = len(s)
    for i in range(1, n - 1):
        for j in range(i + 1, n):
            front, middle, back = s[:i], s[i:j], s[j:]
            if (
                (front in middle and front in back)
                or (middle in front and middle in back)
                or (back in front and back in middle)
            ):
                return True
    return False
