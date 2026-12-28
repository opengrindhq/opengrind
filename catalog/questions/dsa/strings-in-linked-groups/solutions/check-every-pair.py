from collections import Counter


def group_strings(words: list[str]) -> list[int]:
    sets = [set(word) for word in words]
    parent = list(range(len(sets)))

    def find(x):
        while parent[x] != x:
            x = parent[x]
        return x

    for i in range(len(sets)):
        for j in range(i + 1, len(sets)):
            diff = len(sets[i] ^ sets[j])  # letters that only one of the two sets has
            same_size = len(sets[i]) == len(sets[j])
            linked = diff <= 1 or (diff == 2 and same_size)
            if linked:
                root_i = find(i)
                root_j = find(j)
                parent[root_i] = root_j

    sizes = Counter(find(i) for i in range(len(sets)))
    return [len(sizes), max(sizes.values())]
