def group_shifted(strings):
    def shifts_to(a, b):
        if len(a) != len(b):
            return False
        for k in range(26):
            if all((ord(x) - 97 + k) % 26 == ord(y) - 97 for x, y in zip(a, b)):
                return True
        return False

    groups = []
    for word in strings:
        for group in groups:
            if shifts_to(group[0], word):
                group.append(word)
                break
        else:
            groups.append([word])
    return groups
