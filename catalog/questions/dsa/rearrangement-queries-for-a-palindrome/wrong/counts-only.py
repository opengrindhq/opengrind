def can_make_palindrome_queries(s: str, queries: list[list[int]]) -> list[bool]:
    # Wrong on purpose: compares the letter balance but never checks that a range has enough letters to give.
    n = len(s)
    half = n // 2
    left = [[0] * 26 for _ in range(half + 1)]
    right = [[0] * 26 for _ in range(half + 1)]
    bad = [0] * (half + 1)
    for i in range(half):
        partner = s[n - 1 - i]
        left[i + 1] = left[i][:]
        right[i + 1] = right[i][:]
        left[i + 1][ord(s[i]) - 97] += 1
        right[i + 1][ord(partner) - 97] += 1
        bad[i + 1] = bad[i] + (s[i] != partner)

    def span(pre, lo, hi, ch):
        return pre[hi][ch] - pre[lo][ch] if lo < hi else 0

    def bad_in(lo, hi):
        return bad[hi] - bad[lo] if lo < hi else 0

    answers = []
    for a, b, c, d in queries:
        a_lo, a_hi = a, b + 1
        b_lo, b_hi = n - 1 - d, n - c
        x_lo, x_hi = max(a_lo, b_lo), min(a_hi, b_hi)
        if bad_in(a_lo, a_hi) + bad_in(b_lo, b_hi) - bad_in(x_lo, x_hi) != bad[half]:
            answers.append(False)
            continue
        ok = True
        for ch in range(26):
            need_a = span(left, a_lo, a_hi, ch) - span(right, a_lo, a_hi, ch) + span(right, x_lo, x_hi, ch)
            need_b = span(right, b_lo, b_hi, ch) - span(left, b_lo, b_hi, ch) + span(left, x_lo, x_hi, ch)
            if need_a != need_b:
                ok = False
                break
        answers.append(ok)
    return answers
