"""Any split is right as long as every person is in exactly one group, and each group has as many people as
every one of its members asked for. The expected value is one such split, but it is not the only one."""


def check(args, expected, actual) -> bool:
    sizes = args["group_sizes"]
    if not isinstance(actual, list):
        return False
    seen = []
    for group in actual:
        if not isinstance(group, list) or not group:
            return False
        for person in group:
            if not isinstance(person, int) or not 0 <= person < len(sizes):
                return False
            if sizes[person] != len(group):
                return False
            seen.append(person)
    return sorted(seen) == list(range(len(sizes)))
