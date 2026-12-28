from collections import Counter


def group_strings(words: list[str]) -> list[int]:
    # Wrong on purpose: links only words that differ by one added or removed letter, never a swap.
    masks = []
    for word in words:
        mask = 0
        for ch in word:
            mask |= 1 << (ord(ch) - ord("a"))
        masks.append(mask)

    parent = list(range(len(words)))

    def find(x):
        while parent[x] != x:
            x = parent[x]
        return x

    first = {}
    for i, mask in enumerate(masks):
        if mask in first:
            parent[find(i)] = find(first[mask])
        else:
            first[mask] = i
    for i, mask in enumerate(masks):
        smaller = [mask ^ (1 << b) for b in range(26) if mask >> b & 1]
        for key in smaller:
            if key in first:
                parent[find(i)] = find(first[key])

    sizes = Counter(find(i) for i in range(len(words)))
    return [len(sizes), max(sizes.values())]
