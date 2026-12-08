def compress(chars: list[str]) -> list[str]:
    # Wrong on purpose: always writes the count, even for a run of one.
    out = []
    i = 0
    while i < len(chars):
        j = i
        while j < len(chars) and chars[j] == chars[i]:
            j += 1
        out.append(chars[i])
        out.extend(str(j - i))
        i = j
    return out
