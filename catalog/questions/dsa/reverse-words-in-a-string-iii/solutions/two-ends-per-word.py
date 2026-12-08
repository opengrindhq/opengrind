def reverse_words(s):
    chars = list(s)
    start = 0
    for i in range(len(chars) + 1):
        if i == len(chars) or chars[i] == " ":
            lo, hi = start, i - 1
            while lo < hi:
                chars[lo], chars[hi] = chars[hi], chars[lo]
                lo += 1
                hi -= 1
            start = i + 1
    return "".join(chars)
