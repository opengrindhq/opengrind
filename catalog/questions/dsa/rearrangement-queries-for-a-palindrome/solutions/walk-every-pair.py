def can_make_palindrome_queries(s: str, queries: list[list[int]]) -> list[bool]:
    n = len(s)
    half = n // 2
    letters = sorted(set(s))
    answers = []
    for a, b, c, d in queries:
        # Position i is paired with position n - 1 - i, so both ranges become runs of pairs.
        first_lo, first_hi = a, b + 1
        second_lo, second_hi = n - 1 - d, n - c
        # The letters each range holds and has not handed out yet.
        first_spare = {letter: s.count(letter, a, b + 1) for letter in letters}
        second_spare = {letter: s.count(letter, c, d + 1) for letter in letters}
        ok = True
        for i in range(half):
            top, bottom = s[i], s[n - 1 - i]
            in_first = first_lo <= i < first_hi
            in_second = second_lo <= i < second_hi
            shared = in_first and in_second
            if shared:
                continue  # both letters can change, so nothing is decided here
            if in_first:
                first_spare[bottom] -= 1  # bottom is fixed, so the first range must match it
                ok = first_spare[bottom] >= 0
            elif in_second:
                second_spare[top] -= 1
                ok = second_spare[top] >= 0
            else:
                ok = top == bottom
            if not ok:
                break
        # What is left goes to the shared pairs, so both sides need the same letters.
        answers.append(ok and first_spare == second_spare)
    return answers
