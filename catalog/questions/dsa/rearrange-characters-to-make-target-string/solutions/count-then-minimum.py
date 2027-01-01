def rearrange_characters(s: str, target: str) -> int:
    supply = {}  # how many of each letter s has
    for letter in s:
        supply[letter] = supply.get(letter, 0) + 1
    need = {}  # how many of each letter one copy uses
    for letter in target:
        need[letter] = need.get(letter, 0) + 1

    best = len(s)  # never too low: each letter below can only lower it
    for wanted in need:
        have = supply.get(wanted, 0)
        limit = have // need[wanted]  # the copies this one letter is enough for
        best = min(best, limit)
    return best
