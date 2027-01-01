def check_strings(s1: str, s2: str) -> bool:
    balance = [[0] * 26, [0] * 26]
    for i in range(len(s1)):
        group = i % 2
        add = ord(s1[i]) - 97
        take = ord(s2[i]) - 97
        balance[group][add] += 1
        balance[group][take] -= 1
    return all(count == 0 for counts in balance for count in counts)
