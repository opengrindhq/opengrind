def deserialize(s):
    if s[0] != "[":
        return NestedInteger(int(s))
    stack = []
    result = None
    num = ""
    for ch in s:
        if ch == "[":
            stack.append(NestedInteger())
        elif ch == "]" or ch == ",":
            if num:
                stack[-1].add(NestedInteger(int(num)))
                num = ""
            if ch == "]":
                done = stack.pop()
                if stack:
                    stack[-1].add(done)
                else:
                    result = done
        else:
            num += ch
    return result
