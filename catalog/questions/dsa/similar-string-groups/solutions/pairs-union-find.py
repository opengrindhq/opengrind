def num_similar_groups(strs: list[str]) -> int:
    n, length = len(strs), len(strs[0])
    # Read each word as one big number. The XOR of two words has a nonzero byte wherever their letters
    # differ, so counting the zero bytes of the XOR counts the matching positions in C speed.
    numbers = [int.from_bytes(word.encode(), "big") for word in strs]
    parent = list(range(n))

    def root(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]  # halve the path as we go
            x = parent[x]
        return x

    groups = n
    for i in range(n - 1):
        for j in range(i + 1, n):
            differing = length - (numbers[i] ^ numbers[j]).to_bytes(length, "big").count(0)
            # Words that are anagrams are friends when they differ in no place or in exactly two.
            if differing in (0, 2):
                root_i, root_j = root(i), root(j)
                if root_i != root_j:
                    parent[root_i] = root_j
                    groups -= 1
    return groups
