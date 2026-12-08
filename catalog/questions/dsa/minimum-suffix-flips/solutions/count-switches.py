def min_flips(target: str) -> int:
    flips = 0
    previous = "0"  # s starts as all zeros
    for bit in target:
        if bit != previous:
            flips += 1
            previous = bit
    return flips
