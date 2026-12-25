def largest_good_integer(num: str) -> str:
    # Wrong on purpose: only a run of exactly three equal digits counts, so a longer run hides its blocks.
    best = ""
    i = 0
    while i < len(num):
        j = i
        while j < len(num) and num[j] == num[i]:
            j += 1
        length = j - i
        if length == 3 and num[i] * 3 > best:
            best = num[i] * 3
        i = j
    return best
