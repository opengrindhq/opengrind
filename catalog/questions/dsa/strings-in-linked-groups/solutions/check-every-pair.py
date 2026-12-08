from collections import Counter


def group_strings(words: list[str]) -> list[int]:
    sets = [set(word) for word in words]
    parent = list(range(len(sets)))

    def find(x):
        while parent[x] != x:
            x = parent[x]
        return x

    def one_move_apart(a, b):
        diff = len(a ^ b)
        return diff <= 1 or (diff == 2 and len(a) == len(b))

    for i in range(len(sets)):
        for j in range(i + 1, len(sets)):
            if one_move_apart(sets[i], sets[j]):
                parent[find(i)] = find(j)

    sizes = Counter(find(i) for i in range(len(sets)))
    return [len(sizes), max(sizes.values())]
