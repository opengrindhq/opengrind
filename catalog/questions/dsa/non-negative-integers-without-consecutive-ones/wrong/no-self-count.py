def find_integers(n: int) -> int:
    # Wrong on purpose: walks the bits of n as the real solution does, but never adds n itself.
    bits = bin(n)[2:]
    length = len(bits)
    ways = [1, 2]
    while len(ways) <= length:
        ways.append(ways[-1] + ways[-2])
    total = 0
    for index, bit in enumerate(bits):
        if bit == "1":
            total += ways[length - index - 1]
            if index > 0 and bits[index - 1] == "1":
                return total
    return total
