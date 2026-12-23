def reverse_string(s):
    left, right = 0, len(s) - 1
    while left < right:
        first, last = s[left], s[right]
        s[left], s[right] = last, first
        left += 1
        right -= 1
