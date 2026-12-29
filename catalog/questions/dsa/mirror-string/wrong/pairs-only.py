def is_mirror(s: str) -> bool:
    # Wrong on purpose: stops when left and right meet, so a middle letter is never checked.
    mirror = "AHIMOTUVWXY"
    left, right = 0, len(s) - 1
    while left < right:
        first, last = s[left], s[right]
        if first not in mirror or first != last:
            return False
        left += 1
        right -= 1
    return True
