def count_later(s: str, letter: str) -> list[int]:
    """later[i] counts the copies of letter from position i to the end."""
    later = [0] * (len(s) + 1)
    for j in range(len(s) - 1, -1, -1):
        later[j] = later[j + 1] + (s[j] == letter)
    return later


def smallest_subsequence(s: str, k: int, letter: str, repetition: int) -> str:
    n = len(s)
    later = count_later(s, letter)
    kept: list[str] = []
    kept_letters = 0
    for i, c in enumerate(s):
        rest = n - i  # characters still to read, this one included
        ahead = later[i]  # copies of letter among them
        while kept and kept[-1] > c:
            top = kept[-1]
            below = len(kept) - 1
            longest = below + rest  # the longest string we could still build without the top
            if longest < k:
                break
            if top == letter:
                others = kept_letters - 1
                copies = others + ahead  # the most copies we could still have without the top
                if copies < repetition:
                    break
                kept_letters = others
            kept.pop()
        if len(kept) < k:
            owed = repetition - kept_letters  # copies the quota still needs
            free = k - len(kept) - 1  # places left once this character joins
            if c == letter:
                kept.append(c)
                kept_letters += 1
            elif free >= owed:
                kept.append(c)
    return "".join(kept)
