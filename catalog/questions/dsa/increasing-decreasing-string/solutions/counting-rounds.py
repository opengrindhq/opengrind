def sort_string(s):
    counts = [0] * 26
    for ch in s:
        counts[ord(ch) - ord("a")] += 1
    result = []
    while len(result) < len(s):
        for i in range(26):
            if counts[i] > 0:
                result.append(chr(ord("a") + i))
                counts[i] -= 1
        for i in range(25, -1, -1):
            if counts[i] > 0:
                result.append(chr(ord("a") + i))
                counts[i] -= 1
    return "".join(result)
