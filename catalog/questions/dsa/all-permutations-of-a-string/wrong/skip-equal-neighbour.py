def all_permutations(s: str) -> list[str]:
    # Wrong on purpose: at each position, skip a letter equal to the one before it, without checking whether that one is still unused.
    chars = sorted(s)
    n = len(chars)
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
            if i > 0 and chars[i] == chars[i - 1]:
                continue
            used[i] = True
            chosen.append(chars[i])
            build()
            chosen.pop()
            used[i] = False

    build()
    return out
