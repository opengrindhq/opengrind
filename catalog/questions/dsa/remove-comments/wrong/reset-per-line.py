def remove_comments(source):
    # Wrong on purpose: each line is read on its own, so a block comment that is still open at the end of a line is forgotten.
    answer = []
    for line in source:
        out = ""
        in_block = False
        i = 0
        while i < len(line):
            pair = line[i:i + 2]
            if in_block:
                if pair == "*/":
                    in_block = False
                    i += 2
                else:
                    i += 1
            elif pair == "//":
                break
            elif pair == "/*":
                in_block = True
                i += 2
            else:
                out += line[i]
                i += 1
        if out:
            answer.append(out)
    return answer
