MOD = 10**9 + 7


def count_stepping_numbers(low: str, high: str) -> int:
    count = 0
    for first in range(1, 10):
        found = grow(str(first), low, high)
        count = (count + found) % MOD
    return count


def grow(number: str, low: str, high: str) -> int:
    # How many stepping numbers in the range begin with number, itself included.
    # Neither has a leading zero, so the longer of two numbers is larger. Equal lengths compare as text.
    if (len(number), number) > (len(high), high):
        return 0  # adding digits only makes it larger
    found = 1 if (len(number), number) >= (len(low), low) else 0
    last = int(number[-1])
    if last > 0:
        found += grow(number + str(last - 1), low, high)
    if last < 9:
        found += grow(number + str(last + 1), low, high)
    return found
