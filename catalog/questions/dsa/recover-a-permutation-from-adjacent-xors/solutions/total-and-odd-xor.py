def decode(encoded):
    n = len(encoded) + 1
    total = 0
    for v in range(1, n + 1):
        total ^= v
    odd = 0
    for i in range(1, n - 1, 2):
        odd ^= encoded[i]
    first = total ^ odd
    perm = [first]
    for x in encoded:
        previous = perm[-1]
        value = previous ^ x
        perm.append(value)
    return perm
