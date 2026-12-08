def reverse_words(s: list[str]) -> None:
    def reverse(lo: int, hi: int) -> None:
        # Reverse s[lo..hi] in place.
        while lo < hi:
            s[lo], s[hi] = s[hi], s[lo]
            lo += 1
            hi -= 1

    reverse(0, len(s) - 1)
    start = 0
    for i in range(len(s) + 1):
        if i == len(s) or s[i] == " ":
            reverse(start, i - 1)
            start = i + 1
