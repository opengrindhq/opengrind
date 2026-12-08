def plates_between_candles(s: str, queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: the left edge is the last candle at or before l, even when it lies outside the query.
    n = len(s)
    plates_before = [0] * (n + 1)
    for i, ch in enumerate(s):
        plates_before[i + 1] = plates_before[i] + (ch == "*")
    prev_candle = [-1] * n
    last = -1
    for i, ch in enumerate(s):
        if ch == "|":
            last = i
        prev_candle[i] = last
    answers = []
    for l, r in queries:
        a = prev_candle[l]
        b = prev_candle[r]
        answers.append(plates_before[b] - plates_before[a + 1] if a != -1 and a < b else 0)
    return answers
