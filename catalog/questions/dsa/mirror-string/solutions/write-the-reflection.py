def is_mirror(s: str) -> bool:
    mirror = "AHIMOTUVWXY"  # the letters that look the same in a mirror
    reflection = []
    for i in range(len(s) - 1, -1, -1):
        letter = s[i]
        if letter not in mirror:
            return False
        reflection.append(letter)  # its mirror image is the same letter
    return "".join(reflection) == s
