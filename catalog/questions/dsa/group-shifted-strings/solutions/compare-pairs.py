def find_shift(source: str, target: str) -> int:
    if len(source) != len(target):
        return -1
    for shift in range(26):
        if all((ord(a) - 97 + shift) % 26 == ord(b) - 97 for a, b in zip(source, target)):
            return shift
    return -1  # no shift turns source into target


def group_shifted(strings: list[str]) -> list[list[str]]:
    groups: list[list[str]] = []
    for word in strings:
        for group in groups:
            shift = find_shift(group[0], word)
            if shift >= 0:
                group.append(word)
                break
        else:
            groups.append([word])
    return groups
