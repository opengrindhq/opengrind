def convert_date_to_binary(date: str) -> str:
    places = [2048, 1024, 512, 256, 128, 64, 32, 16, 8, 4, 2, 1]
    texts = []
    for part in date.split("-"):
        rest = int(part)
        digits = ""
        for place in places:
            if rest >= place:
                digits += "1"
                rest -= place
            else:
                digits += "0"
        zeros = digits.find("1")  # how many zeros stand in front
        texts.append(digits[zeros:])
    answer = "-".join(texts)
    return answer
