def reverse_vowels(s: str) -> str:
    # Wrong on purpose: the vowels are sorted rather than reversed.
    vowels = sorted(c for c in s if c in "aeiouAEIOU")
    out = []
    k = 0
    for c in s:
        if c in "aeiouAEIOU":
            out.append(vowels[k])
            k += 1
        else:
            out.append(c)
    return "".join(out)
