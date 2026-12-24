def open_lock(deadends: list[str], target: str) -> int:
    # Wrong on purpose: follows one route as deep as it goes, and returns the length of the first one that reaches the target.
    blocked = set(deadends)
    used = set()

    def walk(code, turns):
        if code == target:
            return turns
        used.add(code)
        for wheel in range(4):
            digit = int(code[wheel])
            for step in (1, 9):
                nxt = code[:wheel] + str((digit + step) % 10) + code[wheel + 1:]
                if nxt not in blocked and nxt not in used:
                    found = walk(nxt, turns + 1)
                    if found != -1:
                        return found
        return -1

    return -1 if "0000" in blocked else walk("0000", 0)
