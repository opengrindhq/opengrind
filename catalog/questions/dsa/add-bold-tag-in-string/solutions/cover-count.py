def add_bold_tag(s: str, words: list[str]) -> str:
    n = len(s)
    # Each match adds one to the change where it starts and takes one away just past its end.
    change = [0] * (n + 1)
    for word in words:
        length = len(word)
        for start in range(n - length + 1):
            end = start + length
            matched = s.startswith(word, start)
            if matched:
                change[start] += 1
                change[end] -= 1
    # A character is covered while at least one match is open over it.
    covered = []
    count = 0
    for i in range(n):
        count += change[i]
        covered.append(count > 0)
    result: list[str] = []
    for i in range(n):
        # Tags go only at the edges of a covered part, so matches that overlap or touch share one pair.
        opens = covered[i] and (i == 0 or not covered[i - 1])
        closes = covered[i] and (i == n - 1 or not covered[i + 1])
        if opens:
            result.append("<b>")
        result.append(s[i])
        if closes:
            result.append("</b>")
    return "".join(result)
