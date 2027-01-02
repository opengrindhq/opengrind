VOWELS = 'aeiou'


def longest_near_match(s: str, t: str) -> int:
    n, m = len(s), len(t)
    best = 0
    for i in range(n):
        for j in range(m):
            differ = 0  # positions that differ so far, walking right from s[i] and t[j]
            length = 0  # letters matched from this pair of starts
            while i + length < n and j + length < m:
                a, b = i + length, j + length  # the two positions compared now
                hard = (s[a] in VOWELS) != (t[b] in VOWELS)  # a vowel against a consonant
                if s[a] != t[b]:
                    differ += 1
                if hard or differ == 2:
                    break
                length += 1
            best = max(best, length)
    return best
