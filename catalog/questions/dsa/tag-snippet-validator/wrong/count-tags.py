def is_valid(code):
    open_tags = 0
    closed = False
    i = 0
    n = len(code)
    while i < n:
        end = i
        if open_tags == 0 and (closed or code[i] != "<"):
            return False
        if code[i] != "<":
            i += 1
            continue
        if code.startswith("<![CDATA[", i):
            if open_tags == 0:
                return False
            end = code.find("]]>", i + 9)
            if end < 0:
                return False
            i = end + 3
        elif code.startswith("</", i):
            end = code.find(">", i)
            if end < 0 or open_tags == 0:
                return False
            name = code[i + 2:end]
            open_tags -= 1
            if open_tags == 0:
                closed = True
            i = end + 1
        else:
            end = code.find(">", i)
            if end < 0:
                return False
            name = code[i + 1:end]
            if not (1 <= len(name) <= 9) or not all("A" <= ch <= "Z" for ch in name):
                return False
            open_tags += 1
            i = end + 1
    return closed and open_tags == 0
