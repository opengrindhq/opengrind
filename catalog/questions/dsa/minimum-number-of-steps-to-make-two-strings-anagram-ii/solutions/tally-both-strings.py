def min_steps(s: str, t: str) -> int:
    counts = [0] * 26  # one count for each letter, a to z
    for letter in s:
        slot = ord(letter) - ord("a")
        counts[slot] += 1  # s has one more of this letter
    for letter in t:
        slot = ord(letter) - ord("a")
        counts[slot] -= 1  # t has one to match it
    return add_gaps(counts)


def add_gaps(counts: list[int]) -> int:
    steps = 0
    for letter in "abcdefghijklmnopqrstuvwxyz":
        slot = ord(letter) - ord("a")
        count = counts[slot]
        if count != 0:
            gap = abs(count)  # append this letter gap times to the string that has fewer
            steps += gap
    return steps
