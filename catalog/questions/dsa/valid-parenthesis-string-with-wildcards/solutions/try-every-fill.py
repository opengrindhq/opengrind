from itertools import product


def can_balance(s: str) -> bool:
    spots = [i for i, c in enumerate(s) if c == 'X']
    pairs = {'(': ')', '[': ']', '{': '}'}
    for fill in product('()[]{}', repeat=len(spots)):
        t = list(s)
        for spot, bracket in zip(spots, fill):
            t[spot] = bracket
        stack = []
        ok = True
        for c in t:
            if c in pairs:
                stack.append(c)
                continue
            # A closer must match the last bracket still open.
            opener = stack.pop() if stack else ''
            if pairs.get(opener) != c:
                ok = False
                break
        if ok and not stack:
            return True
    return False
