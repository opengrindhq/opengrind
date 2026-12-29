def encode_string(s: str) -> str:
    # Wrong on purpose: writes every run of equal letters as a count and that letter, even a run of two.
    out = []
    i = 0
    while i < len(s):
        end = i
        while end < len(s) and s[end] == s[i]:
            end += 1
        run = end - i
        out.append(f"{run}[{s[i]}]" if run > 1 else s[i])
        i = end
    return "".join(out)
