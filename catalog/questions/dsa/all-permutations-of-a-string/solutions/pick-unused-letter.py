def all_permutations(s: str) -> list[str]:
    n = len(s)
    used = [False] * n
    chosen: list[str] = []
    out: list[str] = []

    def build() -> None:
        if len(chosen) == n:
            out.append("".join(chosen))
            return
        for i in range(n):
            if used[i]:
                continue
            used[i] = True
            chosen.append(s[i])
            build()
            chosen.pop()
            used[i] = False

    build()
    return out
