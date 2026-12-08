def decode(encoded):
    n = len(encoded) + 1
    for first in range(1, n + 1):
        perm = [first]
        for value in encoded:
            perm.append(perm[-1] ^ value)
        if sorted(perm) == list(range(1, n + 1)):
            return perm
    return []
