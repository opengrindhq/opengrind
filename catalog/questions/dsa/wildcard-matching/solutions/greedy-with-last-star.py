def is_match(s: str, p: str) -> bool:
    i = j = 0
    star_j = -1
    star_i = 0
    while i < len(s):
        letter = s[i]
        # Nothing is wanted once the pattern has run out, so the text left over counts as a mismatch.
        want = p[j] if j < len(p) else ""
        if want == "?" or want == letter:
            i += 1
            j += 1
        elif want == "*":
            star_j = j
            star_i = i
            j += 1
        elif star_j != -1:
            # The last star takes one more character, and the pattern is tried again just after it.
            j = star_j + 1
            star_i += 1
            i = star_i
        else:
            return False
    while j < len(p) and p[j] == "*":
        j += 1
    return j == len(p)
