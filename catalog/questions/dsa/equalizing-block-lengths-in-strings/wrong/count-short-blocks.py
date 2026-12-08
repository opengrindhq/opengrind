def min_additions(s: str) -> int:
    # Wrong on purpose: each short block is counted as needing exactly one letter.
    lengths = []
    i = 0
    while i < len(s):
        j = i
        while j < len(s) and s[j] == s[i]:
            j += 1
        lengths.append(j - i)
        i = j
    longest = max(lengths)
    return sum(1 for n in lengths if n < longest)
