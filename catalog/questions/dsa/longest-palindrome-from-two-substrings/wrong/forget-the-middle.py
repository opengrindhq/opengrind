def palindrome_reach(word):
    n = len(word)
    starts = [0] * (n + 1)
    ends = [0] * (n + 1)
    for centre in range(2 * n - 1):
        left, right = centre // 2, (centre + 1) // 2
        while left >= 0 and right < n and word[left] == word[right]:
            length = right - left + 1
            starts[left] = max(starts[left], length)
            ends[right + 1] = max(ends[right + 1], length)
            left -= 1
            right += 1
    return starts, ends


def longest_joined_palindrome(s, t):
    # Wrong on purpose: only the matching pairs are counted, never a palindrome left in the middle.
    n, m = len(s), len(t)
    starts_s, _ = palindrome_reach(s)
    _, ends_t = palindrome_reach(t)
    best = max(max(starts_s), max(ends_t))
    run = [0] * (m + 1)
    for i in range(n - 1, -1, -1):
        nxt = [0] * (m + 1)
        for e in range(m):
            if s[i] == t[e]:
                nxt[e + 1] = run[e] + 1
                best = max(best, 2 * nxt[e + 1])
        run = nxt
    return best
