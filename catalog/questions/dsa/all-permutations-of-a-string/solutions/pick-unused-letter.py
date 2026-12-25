def all_permutations(s: str) -> list[str]:
    n = len(s)
    used = [False] * n
    chosen: list[str] = []
    out: list[str] = []

    def build() -> None:
        position = len(chosen)  # the position this call fills
        if position == n:
            word = "".join(chosen)
            out.append(word)
            return
        for i in range(n):
            if used[i]:
                continue
            used[i] = True
            chosen.append(s[i])
            build()
            # Taken back, so the next piece starts from the same word. Only the pictures read this variable.
            taken = chosen.pop()
            used[i] = False

    build()
    return out
