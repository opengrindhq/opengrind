def remove_comments(source: list[str]) -> list[str]:
    answer = []
    current = ""  # the line being built; it can carry on past a source line break inside a block comment
    in_block = False
    for line in source:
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
                current += line[i]
                i += 1
        if not in_block and current:
            answer.append(current)
            current = ""
    return answer
