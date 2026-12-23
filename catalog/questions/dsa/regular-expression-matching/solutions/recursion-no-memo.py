def is_match(s: str, p: str) -> bool:
    # Does the text from letter i on match the pattern from place j on?
    def go(i: int, j: int) -> bool:
        if j == len(p):
            matches = i == len(s)
            return matches
        first = i < len(s) and p[j] in (s[i], '.')
        if j + 1 < len(p) and p[j + 1] == '*':
            choice = 'skip'  # zero copies: move past the letter and its star
            skip = go(i, j + 2)
            choice = 'take'  # one more copy: use up a letter and stay at the same star
            take = not skip and first and go(i + 1, j)
            matches = skip or take
        else:
            choice = 'match'
            matches = first and go(i + 1, j + 1)
        return matches

    answer = go(0, 0)
    return answer
