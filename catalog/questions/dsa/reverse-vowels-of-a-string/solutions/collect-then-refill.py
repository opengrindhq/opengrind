def reverse_vowels(s: str) -> str:
    vowels = [c for c in s if c in "aeiouAEIOU"]
    vowels.reverse()
    out = []
    k = 0
    for c in s:
        if c in "aeiouAEIOU":
            out.append(vowels[k])
            k += 1
        else:
            out.append(c)
    return "".join(out)
