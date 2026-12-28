def can_make_palindrome_queries(s: str, queries: list[list[int]]) -> list[bool]:
    n = len(s)
    half = n // 2
    letters = sorted(set(s))
    place = {letter: k for k, letter in enumerate(letters)}

    # Position i of the first half is paired with position n - 1 - i of the second half.
    left = [[0] * len(letters)]   # left[k]: how often each letter is in the first k pairs, first half
    right = [[0] * len(letters)]  # right[k]: the same for their partners in the second half
    bad = [0]                     # bad[k]: mismatched pairs among the first k
    for i in range(half):
        top, bottom = s[i], s[n - 1 - i]
        left.append(left[i][:])
        left[i + 1][place[top]] += 1
        right.append(right[i][:])
        right[i + 1][place[bottom]] += 1
        bad.append(bad[i] + (top != bottom))

    answers = []
    for a, b, c, d in queries:
        first_lo, first_hi = a, b + 1
        second_lo, second_hi = n - 1 - d, n - c  # the second range, as pairs
        both_lo = max(first_lo, second_lo)
        both_hi = max(both_lo, min(first_hi, second_hi))  # equal to both_lo when no pair is shared

        # Pairs that no range touches must already match.
        first_bad = bad[first_hi] - bad[first_lo]
        second_bad = bad[second_hi] - bad[second_lo]
        in_reach = first_bad + second_bad - (bad[both_hi] - bad[both_lo])
        if in_reach != bad[half]:
            answers.append(False)
            continue

        # What each range holds, minus what it owes to the pairs only it touches.
        first_has = [hi - lo for hi, lo in zip(left[first_hi], left[first_lo])]
        first_owes = [
            (hi - lo) - (both_end - both_start)
            for hi, lo, both_end, both_start in zip(right[first_hi], right[first_lo], right[both_hi], right[both_lo])
        ]
        first_spare = [has - owes for has, owes in zip(first_has, first_owes)]
        second_has = [hi - lo for hi, lo in zip(right[second_hi], right[second_lo])]
        second_owes = [
            (hi - lo) - (both_end - both_start)
            for hi, lo, both_end, both_start in zip(left[second_hi], left[second_lo], left[both_hi], left[both_lo])
        ]
        second_spare = [has - owes for has, owes in zip(second_has, second_owes)]
        # A count below zero means a range owes a letter it does not hold.
        answers.append(first_spare == second_spare and min(first_spare) >= 0)
    return answers
