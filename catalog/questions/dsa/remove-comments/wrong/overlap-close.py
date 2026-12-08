def remove_comments(source):
    # Wrong on purpose: the opening slash-star is treated as overlapping the closing star-slash, so /*/ closes at once.
    answer = []
    current = ""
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
                i += 1
            else:
                current += line[i]
                i += 1
        if not in_block and current:
            answer.append(current)
            current = ""
    return answer
