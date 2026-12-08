def count_and_say(n):
    if n == 1:
        return "1"
    prev = count_and_say(n - 1)
    out = []
    i = 0
    while i < len(prev):
        j = i
        while j < len(prev) and prev[j] == prev[i]:
            j += 1
        out.append(str(j - i) + prev[i])
        i = j
    return "".join(out)
