def ternary_tree(expression: str) -> list[str]:
    # Wrong on purpose: split each condition at the first colon after its question mark.
    def build(s):
        if len(s) == 1:
            return (s, None, None)
        q = s.index('?')
        colon = s.index(':', q)
        return (s[0], build(s[q + 1:colon]), build(s[colon + 1:]))
    root = build(expression)
    out = []
    queue = [root]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        if node is None:
            out.append('#')
            continue
        out.append(node[0])
        queue.append(node[1])
        queue.append(node[2])
    while out and out[-1] == '#':
        out.pop()
    return out
