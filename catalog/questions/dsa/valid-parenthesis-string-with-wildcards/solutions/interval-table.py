def can_balance(s: str) -> bool:
    n = len(s)
    # memo[i][j] says whether s[i:j] can be filled into a balanced sequence.
    memo = [[None] * (n + 1) for _ in range(n + 1)]
    pairs = {'(': ')', '[': ']', '{': '}'}

    def compatible(a, b):
        if a == 'X' or b == 'X':
            return a in '([{X' and b in ')]}X'
        return pairs.get(a) == b

    def solve(i, j):
        if i == j:
            return True
        if (j - i) % 2:
            return False
        if memo[i][j] is not None:
            return memo[i][j]
        for k in range(i + 1, j, 2):
            # Pair s[i] with s[k]. That leaves two parts: s[inner:k] inside the pair and s[rest:j] after it.
            first, partner = s[i], s[k]
            inner, rest = i + 1, k + 1
            fits = compatible(first, partner)
            inside = fits and solve(inner, k)
            after = inside and solve(rest, j)
            works = memo[i][j] = fits and inside and after
            if works:
                break
        return memo[i][j]

    return solve(0, n)
