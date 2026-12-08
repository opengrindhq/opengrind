def letter_case_permutation(s: str) -> list[str]:
    out = []

    def walk(i: int, cur: str) -> None:
        if i == len(s):
            out.append(cur)
            return
        ch = s[i]
        if not ch.isalpha():
            return
        walk(i + 1, cur + ch.lower())
        walk(i + 1, cur + ch.upper())

    walk(0, "")
    return out
