def count_adjacent_pairs(strings: list[str]) -> list[int]:
    out = []
    for s in strings:
        count = 0
        for i in range(len(s) - 1):
            repeat = False
            for j in range(i):
                if s[j] == s[i] and s[j + 1] == s[i + 1]:
                    repeat = True
                    break
            if not repeat:
                count += 1
        out.append(count)
    return out
