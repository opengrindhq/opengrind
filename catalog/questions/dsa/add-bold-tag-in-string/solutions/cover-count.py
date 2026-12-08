def add_bold_tag(s: str, words: list[str]) -> str:
    n = len(s)
    # Each word occurrence adds one to the count where it starts and takes one away just past its end.
    change = [0] * (n + 1)
    for word in words:
        for start in range(n - len(word) + 1):
            if s.startswith(word, start):
                change[start] += 1
                change[start + len(word)] -= 1
    # A character is bold while some occurrence covers it.
    covered = []
    count = 0
    for i in range(n):
        count += change[i]
        covered.append(count > 0)
    pieces: list[str] = []
    for i in range(n):
        # A run of covered characters gets one pair of tags, so touching parts merge.
        if covered[i] and (i == 0 or not covered[i - 1]):
            pieces.append("<b>")
        pieces.append(s[i])
        if covered[i] and (i == n - 1 or not covered[i + 1]):
            pieces.append("</b>")
    return "".join(pieces)
