VOWELS = 'aeiou'


def longest_near_match(s: str, t: str) -> int:
    best = 0
    for i in range(len(s)):
        for j in range(len(t)):
            k, used = 0, False
            while i + k < len(s) and j + k < len(t):
                x, y = s[i + k], t[j + k]
                if x != y:
                    if (x in VOWELS) != (y in VOWELS) or used:
                        break
                    used = True
                k += 1
            best = max(best, k)
    return best
