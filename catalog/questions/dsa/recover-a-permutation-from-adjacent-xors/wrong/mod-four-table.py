def decode(encoded):
    n = len(encoded) + 1
    # XOR of 1 through n, from the remainder table (n is odd here)
    total = n if n % 4 == 1 else 0
    odd = 0
    for i in range(1, n - 1, 2):
        odd ^= encoded[i]
    perm = [total ^ odd]
    for x in encoded:
        perm.append(perm[-1] ^ x)
    return perm
