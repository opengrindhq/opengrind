def compress(chars: list[str]) -> list[str]:
    # Wrong on purpose: writes every count as one character, which only gives a digit below ten.
    out = []
    start = 0
    while start < len(chars):
        ch = chars[start]
        end = start
        while end < len(chars) and chars[end] == ch:
            end += 1
        length = end - start
        out.append(ch)
        if length > 1:
            symbol = chr(ord("0") + length)
            out.append(symbol)
        start = end
    return out
