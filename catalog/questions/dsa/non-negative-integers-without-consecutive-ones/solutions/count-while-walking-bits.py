def find_integers(n: int) -> int:
    bits = bin(n)[2:]
    length = len(bits)
    # ways[k]: binary strings of length k with no two 1s side by side. ways[k] = ways[k - 1] + ways[k - 2].
    ways = [1, 2]
    while len(ways) <= length:
        ways.append(ways[-1] + ways[-2])
    total = 0
    for index, bit in enumerate(bits):
        if bit == "1":
            # Put a 0 here. The bits below it are free, as long as they have no two 1s side by side.
            total += ways[length - index - 1]
            # Matching this 1 would need the previous bit of n to be 0, so the walk ends here.
            if index > 0 and bits[index - 1] == "1":
                return total
    # Every bit of n was matched without a clash, so n itself qualifies.
    return total + 1
