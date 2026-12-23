ONES = ["", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine"]
TEENS = ["Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen",
         "Seventeen", "Eighteen", "Nineteen"]
TENS = ["", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety"]
SCALES = [(1_000_000_000, "Billion"), (1_000_000, "Million"), (1_000, "Thousand")]


def below_thousand(n):
    hundreds = n // 100
    tail = n % 100
    tens = tail // 10
    ones = tail % 10
    words = []
    if hundreds > 0:
        words += [ONES[hundreds], "Hundred"]
    if tail >= 20:
        words.append(TENS[tens])
        if ones > 0:
            words.append(ONES[ones])
    elif tail >= 10:
        words.append(TEENS[ones])
    elif tail > 0:
        words.append(ONES[ones])
    text = " ".join(words)
    return text


def number_to_words(num):
    if num == 0:
        return "Zero"
    parts = []
    rest = num
    for value, scale in SCALES:
        block = rest // value
        rest %= value
        if block > 0:
            spelled = below_thousand(block)
            said = spelled + " " + scale
            parts.append(said)
        else:
            said = ""  # a block of zeros says nothing
    block = rest
    if block > 0:
        last = below_thousand(block)  # no scale word
        parts.append(last)
    return " ".join(parts)
