MOD = 10**9 + 7


def next_arrangement(digits: list[int]) -> list[int]:
    """The next distinct arrangement in increasing order, or an empty list after the last one."""
    after = digits[:]
    i = len(after) - 2
    while i >= 0 and after[i] >= after[i + 1]:
        i -= 1
    if i < 0:
        return []
    j = len(after) - 1
    while after[j] <= after[i]:
        j -= 1
    after[i], after[j] = after[j], after[i]
    after[i + 1:] = reversed(after[i + 1:])
    return after


def count_balanced_permutations(num: str) -> int:
    upcoming = sorted(int(ch) for ch in num)
    found = 0
    while upcoming:
        digits = upcoming
        even_sum = sum(digits[0::2])
        odd_sum = sum(digits[1::2])
        if even_sum == odd_sum:
            found = (found + 1) % MOD
        upcoming = next_arrangement(digits)
    return found
