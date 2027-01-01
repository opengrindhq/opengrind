def minimized_string_length(s: str) -> int:
    i = 0
    while i < len(s):
        letter = s[i]
        # Look for the nearest copy of this letter to the left.
        j = i - 1
        while j >= 0 and s[j] != letter:
            j -= 1
        if j >= 0:
            s = s[:j] + s[j + 1:]  # delete it: position i now holds the next letter
        else:
            i += 1
    return len(s)
