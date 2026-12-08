def can_balance(s: str) -> bool:
    from itertools import product
    spots = [i for i, c in enumerate(s) if c == 'X']
    options = '()[]{}'
    pairs = {'(': ')', '[': ']', '{': '}'}
    for fill in product(options, repeat=len(spots)):
        t = list(s)
        for i, c in zip(spots, fill):
            t[i] = c
        stack = []
        ok = True
        for c in t:
            if c in pairs:
                stack.append(c)
            elif not stack or pairs[stack.pop()] != c:
                ok = False
                break
        if ok and not stack:
            return True
    return False
