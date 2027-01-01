def convert_date_to_binary(date: str) -> str:
    texts = []
    for part in date.split("-"):
        rest = int(part)
        digits = []  # the last digit comes first
        while rest > 0:
            bit = rest % 2  # 1 when one is left over after making pairs
            digits.append(str(bit))
            rest //= 2  # the pairs, to be paired in their turn
        texts.append("".join(reversed(digits)))
    answer = "-".join(texts)
    return answer
