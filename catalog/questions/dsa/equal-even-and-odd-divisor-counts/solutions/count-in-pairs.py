from math import isqrt


def split_teams_equally(numbers: list[int]) -> list[bool]:
    result = []
    for n in numbers:
        even = []
        odd = []
        for low in range(1, isqrt(n) + 1):
            remainder = n % low
            if remainder == 0:
                high = n // low
                # A square's root is its own partner, so it goes in once.
                pair = [low] if low == high else [low, high]
                for d in pair:
                    if d % 2 == 0:
                        even.append(d)
                    else:
                        odd.append(d)
        result.append(len(even) == len(odd))
    return result
