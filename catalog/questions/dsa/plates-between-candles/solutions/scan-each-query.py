def plates_between_candles(s: str, queries: list[list[int]]) -> list[int]:
    answers = []
    for l, r in queries:
        seen_candle = False
        pending = 0
        total = 0
        # Walk the part of the row, collecting plates after the first candle; a candle closes them.
        for i in range(l, r + 1):
            if s[i] == "|":
                total += pending
                pending = 0
                seen_candle = True
            elif seen_candle:
                pending += 1
        answers.append(total)
    return answers
