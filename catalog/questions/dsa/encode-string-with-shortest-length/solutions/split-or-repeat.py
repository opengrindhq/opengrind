def encode_string(s: str) -> str:
    memo = {}

    def best(i: int, j: int) -> str:
        if (i, j) in memo:
            return memo[(i, j)]
        sub = s[i:j]
        result = sub
        for k in range(i + 1, j):
            cand = best(i, k) + best(k, j)
            if len(cand) < len(result):
                result = cand
        length = j - i
        p = (sub + sub).find(sub, 1)
        if p < length:
            cand = f'{length // p}[{best(i, i + p)}]'
            if len(cand) < len(result):
                result = cand
        memo[(i, j)] = result
        return result

    return best(0, len(s))
