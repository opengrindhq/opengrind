def is_valid(code):
    stack = []
    closed = False
    i = 0
    n = len(code)
    while i < n:
        if not stack and (closed or code[i] != "<"):
            return False
        if code[i] != "<":
            i += 1
            continue
        if code.startswith("<![CDATA[", i):
            if not stack:
                return False
            end = code.find("]]>", i + 9)
            if end < 0:
                return False
            i = end + 3
        elif code.startswith("</", i):
            end = code.find(">", i)
            if end < 0 or not stack or stack[-1] != code[i + 2:end]:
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
