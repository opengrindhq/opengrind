def count_letters(s: str) -> list[int]:
    # Wrong on purpose: the repeat count is added on top of the one copy already counted.
    freq = [0] * 26
    i = 0
    while i < len(s):
        if i + 2 < len(s) and s[i + 2] == '#':
            letter = int(s[i:i + 2])
            i += 3
        else:
            letter = int(s[i])
            i += 1
        freq[letter - 1] += 1
        if i < len(s) and s[i] == '[':
            end = s.index(']', i)
            freq[letter - 1] += int(s[i + 1:end])
            i = end + 1
    return freq
