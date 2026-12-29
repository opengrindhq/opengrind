def min_cost_split(s: str, words: list[str], costs: list[int]) -> list[int]:
    mod = 1000000007
    n = len(s)
    inf = float('inf')

    # The lowest cost of splitting s[start:], and how many splits reach it.
    def cheapest_from(start: int) -> list[int]:
        if start == n:
            return [0, 1]
        best = inf
        ways = 0
        for word, cost in zip(words, costs):
            if not s.startswith(word, start):
                continue
            end = start + len(word)
            rest, rest_ways = cheapest_from(end)
            if rest == inf:
                continue
            total = cost + rest
            if total < best:
                best = total
                ways = rest_ways
            elif total == best:
                ways = (ways + rest_ways) % mod
        return [best, ways]

    answer = cheapest_from(0)
    if answer[0] == inf:
        return [-1, 0]
    return answer
