def can_make_palindrome_queries(s: str, queries: list[list[int]]) -> list[bool]:
    n = len(s)
    half = n // 2
    # Each letter's count is a 20-bit field of one integer, so all 26 counts add and subtract in one step.
    FIELD = 20
    BIAS = 1 << 19
    BIAS_ALL = sum(BIAS << (FIELD * k) for k in range(26))

    def unit(ch):
        return 1 << (FIELD * (ord(ch) - ord("a")))

    # Position i of the first half is paired with position n - 1 - i of the second half.
    left = [0] * (half + 1)   # letters of s[0:k]
    right = [0] * (half + 1)  # the partner letters of the first k positions
    bad = [0] * (half + 1)    # mismatched pairs among the first k positions
    for i in range(half):
        partner = s[n - 1 - i]
        left[i + 1] = left[i] + unit(s[i])
        right[i + 1] = right[i] + unit(partner)
        bad[i + 1] = bad[i] + (s[i] != partner)

    def span(prefix, lo, hi):
        return prefix[hi] - prefix[lo] if lo < hi else 0

    answers = []
    for a, b, c, d in queries:
        a_lo, a_hi = a, b + 1
        b_lo, b_hi = n - 1 - d, n - c  # the second-half range, seen through the mirror
        x_lo, x_hi = max(a_lo, b_lo), min(a_hi, b_hi)
        # Pairs that no range touches must already match.
        touched = span(bad, a_lo, a_hi) + span(bad, b_lo, b_hi) - span(bad, x_lo, x_hi)
        if touched != bad[half]:
            answers.append(False)
            continue
        # The letters the first range must hold, against the letters the second range must hold.
        need_a = span(left, a_lo, a_hi) - span(right, a_lo, a_hi) + span(right, x_lo, x_hi)
        need_b = span(right, b_lo, b_hi) - span(left, b_lo, b_hi) + span(left, x_lo, x_hi)
        # A negative count means a range would have to give away a letter it does not have.
        enough = ((need_a + BIAS_ALL) & BIAS_ALL) == BIAS_ALL
        answers.append(need_a == need_b and enough)
    return answers
