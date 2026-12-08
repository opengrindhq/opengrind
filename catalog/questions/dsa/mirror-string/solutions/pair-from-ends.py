MIRROR_LETTERS = "AHIMOTUVWXY"


def is_mirror(s: str) -> bool:
    left, right = 0, len(s) - 1
    while left <= right:
        if s[left] not in MIRROR_LETTERS or s[left] != s[right]:
            return False
        left += 1
        right -= 1
    return True
