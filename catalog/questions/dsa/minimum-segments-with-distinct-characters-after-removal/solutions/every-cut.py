def min_segments(s: str) -> int:
    best = None
    # A letter that isn't in s deletes nothing, so it never does better than one that is.
    for letter in sorted(set(s)):
        t = s.replace(letter, '')
        # plans[i]: the first i letters of t, cut into the fewest segments
        plans = [[]]
        for i in range(1, len(t) + 1):
            # The last segment runs from j to i. Keep it only when its letters all differ.
            plans.append(min([plans[j] + [t[j:i]] for j in range(i) if len(set(t[j:i])) == i - j], key=len))
        plan = plans[len(t)]
        count = len(plan)
        if best is None or count < best:
            best = count
    return best
