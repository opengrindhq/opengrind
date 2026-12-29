from itertools import combinations


def min_deletions(s: str) -> int:
    digits = sorted(set(s))
    best = max(s.count(d) for d in digits)    # one digit, repeated
    for x, y in combinations(digits, 2):
        places = [i for i, c in enumerate(s) if c == x or c == y]
        turns = 0
        last = ""
        for i in places:
            c = s[i]
            if c != last:    # the other digit: it takes its turn
                turns += 1
                last = c
        even = turns - turns % 2    # an odd length fails, so drop one
        best = max(best, even)
    fewest = len(s) - best
    return fewest
