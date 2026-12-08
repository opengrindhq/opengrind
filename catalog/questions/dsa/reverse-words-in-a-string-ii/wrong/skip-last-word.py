def reverse_words(s: list[str]) -> None:
    # Wrong on purpose: the last word has no space after it, so it is never reversed back.
    def reverse(lo: int, hi: int) -> None:
        while lo < hi:
            s[lo], s[hi] = s[hi], s[lo]
            lo += 1
            hi -= 1

    reverse(0, len(s) - 1)
    start = 0
    for i in range(len(s)):
        if s[i] == " ":
            reverse(start, i - 1)
            start = i + 1
