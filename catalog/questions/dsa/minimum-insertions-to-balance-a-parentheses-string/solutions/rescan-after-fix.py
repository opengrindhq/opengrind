def min_insertions(s):
    text = s
    added = 0
    while True:
        # Find the first place the text breaks the rule, fix it, and scan again from the start.
        opens = 0
        i = 0
        fix = None
        while i < len(text):
            if text[i] == "(":
                opens += 1
                i += 1
            elif i + 1 < len(text) and text[i + 1] == ")":
                if opens == 0:
                    fix = (i, "(")
                    break
                opens -= 1
                i += 2
            else:
                fix = (i + 1, ")")
                break
        if fix is None:
            return added + 2 * opens
        pos, ch = fix
        text = text[:pos] + ch + text[pos:]
        added += 1
