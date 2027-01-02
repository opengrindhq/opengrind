def valid_strings(n):
    result = []
    for number in range(1 << n):
        text = format(number, "b").zfill(n)
        # The place of the first two zeros side by side, or -1.
        pair = text.find("00")
        if pair == -1:
            result.append(text)
    return result
