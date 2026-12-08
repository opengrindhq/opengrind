"""Several sets can share the largest size, so this checks the answer rather than matching one. It must hold as many
values as the expected answer, each one taken from nums and no value twice. Sorted, each value must divide the next,
which makes every pair divide one another."""


def check(args, expected, actual):
    if not isinstance(actual, list) or len(actual) != len(expected):
        return False
    available = set(args["nums"])
    if len(set(actual)) != len(actual) or any(x not in available for x in actual):
        return False
    chain = sorted(actual)
    return all(chain[i + 1] % chain[i] == 0 for i in range(len(chain) - 1))
