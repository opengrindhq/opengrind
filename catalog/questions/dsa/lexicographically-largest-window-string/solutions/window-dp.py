def largest_window_string(s: str) -> str:
    memo = {}

    def best(l: int, r: int) -> str:
        if l > r:
            return ''
        if (l, r) in memo:
            return memo[(l, r)]
        top = max(s[l:r + 1])
        result = ''
        for i in range(l, r + 1):
            if s[i] != top:
                continue
            candidate = s[i] + max(best(i + 1, r), best(l, i - 1))
            if candidate > result:
                result = candidate
        memo[(l, r)] = result
        return result

    return best(0, len(s) - 1)
