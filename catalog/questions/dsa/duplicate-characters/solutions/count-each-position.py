def duplicate_characters(s: str) -> list[str]:
    result = []
    n = len(s)
    for i in range(n):
        count = 0
        first = True
        for j in range(n):
            if s[j] == s[i]:
                count += 1
                if j < i:
                    first = False
        if first and count > 1:
            result.append(f'{s[i]} {count}')
    return result
