MOD = 10**9 + 7


def find_good_strings(n: int, s1: str, s2: str, evil: str) -> int:
    good = 0
    upcoming = s1
    while True:
        word = upcoming
        at = word.find(evil)  # where evil starts in word, or -1
        if at < 0:
            good += 1
        if word >= s2:
            break
        # The next string in order: raise the last letter that isn't z, and turn every z after it into a.
        last = n - 1
        while word[last] == "z":
            last -= 1
        upcoming = word[:last] + chr(ord(word[last]) + 1) + "a" * (n - 1 - last)
    return good % MOD
