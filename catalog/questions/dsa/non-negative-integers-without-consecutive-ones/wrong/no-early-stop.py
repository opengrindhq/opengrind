def find_integers(n: int) -> int:
    # Wrong on purpose: keeps walking after n has two 1s side by side.
    bits = bin(n)[2:]
    length = len(bits)
    ways = [1, 2]
    while len(ways) <= length:
        ways.append(ways[-1] + ways[-2])
    total = 0
    for index, bit in enumerate(bits):
        if bit == "1":
            total += ways[length - index - 1]
    return total + 1
