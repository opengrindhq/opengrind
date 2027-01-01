from itertools import permutations


def total_numbers(digits: list[int]) -> int:
    found = set()
    for i, j, k in permutations(range(len(digits)), 3):  # three different positions, in every order
        first, middle, last = digits[i], digits[j], digits[k]
        number = 100 * first + 10 * middle + last
        if first != 0 and last % 2 == 0:
            found.add(number)  # a set keeps a repeated number once
    return len(found)
