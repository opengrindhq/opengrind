def convert(s: str, num_rows: int) -> str:
    if num_rows == 1:
        return s
    bottom = num_rows - 1
    period = 2 * bottom  # letters in one trip down and back up
    row_of = []
    for i, ch in enumerate(s):
        k = i % period  # the letter's place in its trip
        row = k if k <= bottom else period - k
        row_of.append(row)
    result = []
    for r in range(num_rows):
        for i, ch in enumerate(s):
            if row_of[i] == r:
                result.append(ch)
    return "".join(result)
