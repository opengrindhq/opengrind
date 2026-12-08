def check_strings(s1: str, s2: str) -> bool:
    balance = [[0] * 26, [0] * 26]
    for i, (a, b) in enumerate(zip(s1, s2)):
        group = balance[i % 2]
        group[ord(a) - 97] += 1
        group[ord(b) - 97] -= 1
    return all(count == 0 for group in balance for count in group)
