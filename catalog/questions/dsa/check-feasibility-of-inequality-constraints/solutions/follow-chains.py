def check_constraints(constraints: list[str]) -> bool:
    # An arrow (source, target, gap, sign) means target < source + gap, or <= when the sign is '<='.
    # '0' stands for the number zero, so a constant is a gap from it.
    arrows = []
    for text in constraints:
        left, op, right = text.split()
        if right.isalpha():
            other, k = right, 0
        else:
            other, k = '0', int(right)
        if op[0] == '<':
            arrows.append((other, left, k, op))
        else:
            arrows.append((left, other, -k, op.replace('>', '<')))
    out = {}
    for source, target, gap, sign in arrows:
        out.setdefault(source, []).append((target, gap, sign))

    on_chain = set()

    def clash(node: str, total: int, strict: bool) -> bool:
        # The chain so far says node < start + total, or <= when no step was strict.
        back = node in on_chain
        if back:
            return node == start and (total < 0 or (total == 0 and strict))
        on_chain.add(node)
        for target, gap, sign in out.get(node, []):
            if clash(target, total + gap, strict or sign == '<'):
                return True
        on_chain.remove(node)
        return False

    for start in out:
        if clash(start, 0, False):
            return False
    return True
