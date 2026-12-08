def full_justify(words: list[str], max_width: int) -> list[str]:
    lines = []
    i = 0
    while i < len(words):
        # Pack as many words as fit, with one space between each pair.
        end = i + 1
        length = len(words[i])
        while end < len(words) and length + 1 + len(words[end]) <= max_width:
            length += 1 + len(words[end])
            end += 1
        group = words[i:end]
        if end == len(words) or len(group) == 1:
            text = " ".join(group)
            lines.append(text + " " * (max_width - len(text)))
        else:
            gaps = len(group) - 1
            spare = max_width - sum(len(word) for word in group)
            each, extra = divmod(spare, gaps)
            parts = []
            for k, word in enumerate(group[:-1]):
                # The first `extra` gaps, counting from the left, take one more space.
                parts.append(word + " " * (each + (1 if k < extra else 0)))
            parts.append(group[-1])
            lines.append("".join(parts))
        i = end
    return lines
