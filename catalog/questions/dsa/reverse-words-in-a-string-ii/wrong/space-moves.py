def reverse_words(s: list[str]) -> None:
    # Wrong on purpose: each word is reversed together with the space after it.
    def reverse(lo: int, hi: int) -> None:
        while lo < hi:
            s[lo], s[hi] = s[hi], s[lo]
            lo += 1
            hi -= 1

    reverse(0, len(s) - 1)
    start = 0
    for i in range(len(s)):
        if s[i] == " ":
            reverse(start, i)
            start = i + 1
    reverse(start, len(s) - 1)
