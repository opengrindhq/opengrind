def count_of_atoms(formula: str) -> str:
    # Wrong on purpose: reads the count after a closing bracket but applies it as 1.
    i, n = 0, len(formula)
    frames = [{}]
    while i < n:
        ch = formula[i]
        if ch == "(":
            frames.append({})
            i += 1
        elif ch == ")":
            i += 1
            while i < n and formula[i].isdigit():
                i += 1
            group = frames.pop()
            for name, count in group.items():
                frames[-1][name] = frames[-1].get(name, 0) + count
        else:
            start = i
            i += 1
            while i < n and formula[i].islower():
                i += 1
            name = formula[start:i]
            start = i
            while i < n and formula[i].isdigit():
                i += 1
            frames[-1][name] = frames[-1].get(name, 0) + int(formula[start:i] or 1)
    out = []
    for name in sorted(frames[0]):
        out.append(name)
        if frames[0][name] > 1:
            out.append(str(frames[0][name]))
    return "".join(out)
