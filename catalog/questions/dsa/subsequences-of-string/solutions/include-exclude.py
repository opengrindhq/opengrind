def subsequences(s: str) -> list[str]:
    result = []
    chosen = []

    def build(i: int) -> None:
        if i == len(s):
            if chosen:
                result.append(''.join(chosen))
            return
        build(i + 1)  # drop this letter
        chosen.append(s[i])  # keep this letter
        build(i + 1)
        chosen.pop()  # take it back off

    build(0)
    return result
