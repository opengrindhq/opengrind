def reverse_words(s):
    chars = list(s)
    n = len(chars)
    start = 0
    for i in range(n + 1):
        # A space ends a word, and so does the end of the line.
        if i == n or chars[i] == " ":
            end = i - 1
            lo, hi = start, end
            while lo < hi:
                first, last = chars[lo], chars[hi]
                chars[lo], chars[hi] = last, first
                lo += 1
                hi -= 1
            start = i + 1
    return "".join(chars)
