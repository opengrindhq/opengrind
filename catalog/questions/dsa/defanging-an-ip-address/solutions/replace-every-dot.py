def defang_i_paddr(address):
    out = []
    for i, ch in enumerate(address):
        if ch == ".":
            out.append("[.]")
        else:
            out.append(ch)
    return "".join(out)
