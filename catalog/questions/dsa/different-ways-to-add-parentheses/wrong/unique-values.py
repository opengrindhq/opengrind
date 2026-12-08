def diff_ways_to_compute(expression: str) -> list[int]:
    # Wrong on purpose: each value is kept once, so groupings that give the same value are lost.
    def ways(text):
        if text.isdigit():
            return [int(text)]
        out = []
        for i, ch in enumerate(text):
            if ch in "+-*":
                for a in ways(text[:i]):
                    for b in ways(text[i + 1:]):
                        if ch == "+":
                            out.append(a + b)
                        elif ch == "-":
                            out.append(a - b)
                        else:
                            out.append(a * b)
        return out

    return list(set(ways(expression)))
