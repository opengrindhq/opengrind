def count_monsters(levels: int, modulus: int) -> int:
    current = [2]  # the power of every monster in the level before
    total = 1
    for level in range(2, levels + 1):
        following = []  # the power of every monster in this level
        for power in current:
            produced = (power * power + 1) % modulus
            for child in range(produced):
                following.append(child)
            total += produced
        current = following
    return total % modulus
