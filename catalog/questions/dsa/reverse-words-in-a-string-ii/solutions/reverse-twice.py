def reverse_words(s: list[str]) -> None:
    def reverse(first: int, last: int) -> None:
        # Reverse s[first..last] in place: swap the two ends, then move inward.
        lo, hi = first, last
        while lo < hi:
            s[lo], s[hi] = s[hi], s[lo]
            lo += 1
            hi -= 1

    n = len(s)
    reverse(0, n - 1)
    start = 0
    # One pass more than there are characters: the last word ends at n, where there is no space.
    for i in range(n + 1):
        if i == n or s[i] == " ":
            first, last = start, i - 1
            reverse(first, last)
            start = i + 1
