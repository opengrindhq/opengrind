def min_palindrome_gap(x: int) -> int:
    bits = bin(x)[2:]
    n = len(bits)
    half = (n + 1) // 2  # an odd length counts its middle bit here

    mirrored = list(bits)
    for i in range(half):
        partner = n - 1 - i
        mirrored[partner] = mirrored[i]
    total = int(''.join(mirrored), 2)
    if total > x:
        return total - x

    # Add one to the top half, from its last bit leftwards, and keep each partner equal.
    place = half - 1
    while place >= 0 and mirrored[place] == '1':
        mirrored[place] = mirrored[n - 1 - place] = '0'
        place -= 1
    if place < 0:
        return -1  # the top half was all ones, so the carry has nowhere to go
    mirrored[place] = mirrored[n - 1 - place] = '1'
    total = int(''.join(mirrored), 2)
    return total - x
