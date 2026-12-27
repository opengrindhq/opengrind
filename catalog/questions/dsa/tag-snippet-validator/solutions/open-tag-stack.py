def is_valid(code):
    stack = []  # names of the tags still open, newest last
    closed = False  # has the outer tag pair ended?
    i = 0
    n = len(code)
    while i < n:
        end = i  # the last character of the piece that starts at i
        if not stack and (closed or code[i] != "<"):
            return False
        if code[i] != "<":
            i += 1
            continue
        if code.startswith("<![CDATA[", i):
            if not stack:
                return False
            marker = code.find("]]>", i + 9)
            if marker < 0:
                return False
            end = marker + 2  # everything up to the first ]]> is plain text
            i = end + 1
        elif code.startswith("</", i):
            end = code.find(">", i)
            if end < 0 or not stack:
                return False
            name = code[i + 2:end]
            if name != stack[-1]:  # only the newest open tag may close
                return False
            stack.pop()
            if not stack:
                closed = True
            i = end + 1
        else:
            end = code.find(">", i)
            if end < 0:
                return False
            name = code[i + 1:end]
            if not (1 <= len(name) <= 9) or not all("A" <= ch <= "Z" for ch in name):
                return False
            stack.append(name)
            i = end + 1
    return closed and not stack
