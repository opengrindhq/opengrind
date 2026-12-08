ONES = ["", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine"]
TEENS = ["Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen",
         "Seventeen", "Eighteen", "Nineteen"]
TENS = ["", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety"]
SCALES = [(1_000_000_000, "Billion"), (1_000_000, "Million"), (1_000, "Thousand")]


def below_thousand(n):
    words = []
    if n >= 100:
        words += [ONES[n // 100], "Hundred"]
        # Wrong on purpose: a British-style And after the hundreds.
        if n % 100:
            words.append("And")
    rest = n % 100
    if rest >= 20:
        words.append(TENS[rest // 10])
        if rest % 10:
            words.append(ONES[rest % 10])
    elif rest >= 10:
        words.append(TEENS[rest - 10])
    elif rest:
        words.append(ONES[rest])
    return words


def number_to_words(num):
    if num == 0:
        return "Zero"
    words = []
    for value, scale in SCALES:
        group = num // value
        if group:
            words += below_thousand(group) + [scale]
        num %= value
    words += below_thousand(num)
    return " ".join(words)
