def count_letters(s: str) -> list[int]:
    freq = [0] * 26
    i = 0
    n = len(s)
    while i < n:
        if i + 2 < n and s[i + 2] == '#':
            letter = int(s[i:i + 2])
            i += 3
        else:
            letter = int(s[i])
            i += 1
        times = 1
        if i < n and s[i] == '[':
            end = s.index(']', i)
            times = int(s[i + 1:end])
            i = end + 1
        spot = letter - 1
        freq[spot] += times
    return freq
