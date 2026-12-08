def can_balance(s: str) -> bool:
    n = len(s)
    memo = {}
    pairs = {'(': ')', '[': ']', '{': '}'}

    def compatible(a, b):
        if a == 'X' or b == 'X':
            return a in '([{X' and b in ')]}X'
        return pairs.get(a) == b

    def solve(i, j):
        # Can s[i:j] be filled into a balanced sequence?
        if i == j:
            return True
        if (j - i) % 2:
            return False
        if (i, j) in memo:
            return memo[(i, j)]
        result = False
        for k in range(i + 1, j, 2):
            if compatible(s[i], s[k]) and solve(i + 1, k) and solve(k + 1, j):
                result = True
                break
        memo[(i, j)] = result
        return result

    return solve(0, n)
