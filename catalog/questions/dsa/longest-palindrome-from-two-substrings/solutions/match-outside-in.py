def palindrome_reach(word):
    # starts[i]: longest palindrome beginning at i. ends[j + 1]: longest palindrome ending at j.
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
    n, m = len(s), len(t)
    starts_s, _ = palindrome_reach(s)
    _, ends_t = palindrome_reach(t)
    best = max(max(starts_s), max(ends_t))

    # from_t[e][p]: best with p matched characters ending at t[e], where t keeps a palindrome just before them.
    from_t = []
    for e in range(m):
        row = [0]
        for p in range(1, min(n, e + 1) + 1):
            row.append(max(row[-1], 2 * p + ends_t[e - p + 1]))
        from_t.append(row)

    # run[e + 1]: matched characters ending at t[e] for the row below (i + 1), as the walk moves up.
    run = [0] * (m + 1)
    for i in range(n - 1, -1, -1):
        # from_s[q]: best with q matched characters starting at s[i], where s keeps a palindrome just after them.
        from_s = [0]
        for q in range(1, min(m, n - i) + 1):
            from_s.append(max(from_s[-1], 2 * q + starts_s[i + q]))
        nxt = [0] * (m + 1)
        for e in range(m):
            if s[i] == t[e]:
                length = run[e] + 1
                nxt[e + 1] = length
                best = max(best, from_t[e][length], from_s[length])
        run = nxt
    return best
