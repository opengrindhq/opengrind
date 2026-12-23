def compress(chars: list[str]) -> list[str]:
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
            out.extend(str(length))
        start = end
    return out
