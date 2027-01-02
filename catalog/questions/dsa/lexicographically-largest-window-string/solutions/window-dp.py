def largest_window_string(s: str) -> str:
    n = len(s)
    # memo[l][r] is the largest string the window l..r can build; '' means not worked out yet.
    memo = [[''] * n for _ in range(n)]

    def best(l: int, r: int) -> str:
        if l > r:
            return ''
        if memo[l][r]:
            return memo[l][r]
        top = max(s[l:r + 1])
        result = ''
        for i in range(l, r + 1):
            if s[i] != top:
                continue
            right = best(i + 1, r)
            left = best(l, i - 1)
            rest = max(right, left)
            candidate = top + rest
            if candidate > result:
                result = candidate
        memo[l][r] = result
        return result

    answer = best(0, n - 1)
    return answer
