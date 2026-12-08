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

    return typed(s) == typed(t)
