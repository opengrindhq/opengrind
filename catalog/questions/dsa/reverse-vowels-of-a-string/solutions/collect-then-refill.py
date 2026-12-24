def reverse_vowels(s: str) -> str:
    backwards = [c for c in s if c in "aeiouAEIOU"]
    backwards.reverse()
    out = []
    k = 0
    for i, c in enumerate(s):
        if c in "aeiouAEIOU":
            out.append(backwards[k])
            k += 1
        else:
            out.append(c)
    return "".join(out)
