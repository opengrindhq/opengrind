def kth_special(l: int, r: int, k: int) -> int:
    found = 0
    for x in range(l, r + 1):
        if contains_pattern(x):
            found += 1
            if found == k:
                return x
    return -1


# The three digits starting at place i spell 101 when the low three bits of x >> i equal 5.
def contains_pattern(x: int) -> bool:
    for i in range(x.bit_length()):
        window = (x >> i) & 7
        if window == 5:
            return True
    return False
