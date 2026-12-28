from collections import Counter


def group_strings(words: list[str]) -> list[int]:
    parent = list(range(len(words)))

    def find(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    owner = {}  # key (a letter set as a bitmask) -> the first word seen with that key
    for i, word in enumerate(words):
        mask = 0
        for ch in word:
            mask |= 1 << (ord(ch) - ord("a"))
        keys = [mask] + [mask & ~(1 << b) for b in range(26) if mask >> b & 1]
        for key in keys:
            if key in owner:
                first = owner[key]
                root_i = find(i)
                root_first = find(first)
                apart = root_i != root_first
                if apart:  # two groups become one
                    parent[root_i] = root_first
            else:
                owner[key] = i

    sizes = Counter(find(i) for i in range(len(words)))
    return [len(sizes), max(sizes.values())]
