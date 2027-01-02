def count_letters(s: str) -> list[int]:
    message = ''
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
        name = chr(ord('A') + letter - 1)
        message += name * times
    freq = [0] * 26
    for name in message:
        freq[ord(name) - ord('A')] += 1
    return freq
