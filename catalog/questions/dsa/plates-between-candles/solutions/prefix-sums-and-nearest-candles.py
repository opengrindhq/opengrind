def plates_between_candles(s: str, queries: list[list[int]]) -> list[int]:
    n = len(s)
    # plates_before[i] counts the plates in s[0:i].
    plates_before = [0] * (n + 1)
    for i, ch in enumerate(s):
        plates_before[i + 1] = plates_before[i] + (ch == "*")
    # next_candle[i] is the first candle at or after i, or n if there is none.
    next_candle = [n] * (n + 1)
    for i in range(n - 1, -1, -1):
        next_candle[i] = i if s[i] == "|" else next_candle[i + 1]
    # prev_candle[i] is the last candle at or before i, or -1 if there is none.
    prev_candle = [-1] * n
    last = -1
    for i, ch in enumerate(s):
        if ch == "|":
            last = i
        prev_candle[i] = last
    answers = []
    for l, r in queries:
        a = next_candle[l]
        b = prev_candle[r]
        # The plates strictly between the first candle inside the query and the last one.
        answers.append(plates_before[b] - plates_before[a + 1] if a < b else 0)
    return answers
