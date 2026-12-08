def remove_stars(s):
    chars = list(s)
    while "*" in chars:
        i = chars.index("*")
        # No star is left of i, so the letter just before it is still standing and is the one it cancels.
        del chars[i - 1:i + 1]
    return "".join(chars)
