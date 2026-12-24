def full_justify(words: list[str], max_width: int) -> list[str]:
    lines = []
    i = 0
    while i < len(words):
        # Take words while the next one, and the space before it, still fit.
        end = i + 1
        length = len(words[i])
        while end < len(words):
            word = words[end]
            need = length + 1 + len(word)
            if need > max_width:
                break
            length = need
            end += 1
        gaps = end - i - 1
        if end == len(words) or gaps == 0:
            text = " ".join(words[i:end])
            lines.append(text + " " * (max_width - len(text)))
        else:
            letters = sum(len(word) for word in words[i:end])
            spare = max_width - letters
            each, extra = divmod(spare, gaps)
            line = words[i]
            for k in range(gaps):
                # The first `extra` gaps, counting from the left, take one more space.
                bonus = 1 if k < extra else 0
                spaces = each + bonus
                line += " " * spaces + words[i + k + 1]
            lines.append(line)
        i = end
    return lines
