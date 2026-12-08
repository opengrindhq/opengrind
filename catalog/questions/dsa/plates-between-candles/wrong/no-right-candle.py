def plates_between_candles(s: str, queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: counts the plates after the first candle in the query, without needing a candle on the right.
    n = len(s)
    plates_before = [0] * (n + 1)
    for i, ch in enumerate(s):
        plates_before[i + 1] = plates_before[i] + (ch == "*")
    next_candle = [n] * (n + 1)
    for i in range(n - 1, -1, -1):
        next_candle[i] = i if s[i] == "|" else next_candle[i + 1]
    answers = []
    for l, r in queries:
        a = next_candle[l]
        answers.append(plates_before[r + 1] - plates_before[a + 1] if a <= r else 0)
    return answers
