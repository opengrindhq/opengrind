def find_integers(n: int) -> int:
    bits = bin(n)[2:]
    length = len(bits)
    # ways[k]: how many patterns of k bits have no two 1s side by side.
    ways = [1, 2]
    while len(ways) <= length:
        size = len(ways)
        starts_0 = ways[size - 1]  # a 0, then any shorter pattern
        starts_10 = ways[size - 2]  # a 1 needs a 0 after it, then any pattern of what is left
        ways.append(starts_0 + starts_10)
    total = 0
    for index, bit in enumerate(bits):
        shift = length - index - 1  # how many bits are below this one
        if bit == "1":
            # A 0 here makes the number smaller than n, so the bits below are free.
            added = ways[shift]
            total += added
            # Two 1s in a row: nothing that still matches n can count, n included.
            if index > 0 and bits[index - 1] == "1":
                return total
    total += 1  # every bit matched without a pair of 1s, so n itself counts
    return total
