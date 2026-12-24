def backspace_compare(s: str, t: str) -> bool:
    def typed(text: str) -> list[str]:
        out = []
        for ch in text:
            if ch == "#":
                if out:
                    out.pop()
            else:
                out.append(ch)
        return out

    left_s = typed(s)
    left_t = typed(t)
    return left_s == left_t
