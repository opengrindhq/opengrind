def rearrange_characters(s: str, target: str) -> int:
    letters = list(s)
    made = 0
    while made < len(s):  # a copy uses at least one letter, so there are never more copies than that
        spare = list(letters)  # the letters no copy has used yet
        for letter in target:
            if letter not in spare:
                return made
            place = spare.index(letter)
            spare.pop(place)  # used: nothing else can take it
        letters = spare
        made += 1
    return made
