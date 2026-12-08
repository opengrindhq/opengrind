def subsequences(s: str) -> list[str]:
    result = []
    chosen = []

    def build(i: int) -> None:
        if i == len(s):
            if chosen:
                result.append(''.join(chosen))
            return
        build(i + 1)
        chosen.append(s[i])
        build(i + 1)
        chosen.pop()

    build(0)
    return result
