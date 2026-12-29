def is_mirror(s: str) -> bool:
    mirror = "AHIMOTUVWXY"  # the letters that look the same in a mirror
    left, right = 0, len(s) - 1
    while left <= right:
        first, last = s[left], s[right]
        if first not in mirror or first != last:
            return False
        left += 1
        right -= 1
    return True
