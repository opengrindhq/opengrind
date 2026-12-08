def add_bold_tag(s: str, words: list[str]) -> str:
    n = len(s)
    change = [0] * (n + 1)
    for word in words:
        # Wrong on purpose: only the first place each word appears is bolded.
        for start in range(n - len(word) + 1):
            if s.startswith(word, start):
                change[start] += 1
                change[start + len(word)] -= 1
                break
    covered = []
    count = 0
    for i in range(n):
        count += change[i]
        covered.append(count > 0)
    pieces: list[str] = []
    for i in range(n):
        if covered[i] and (i == 0 or not covered[i - 1]):
            pieces.append("<b>")
        pieces.append(s[i])
        if covered[i] and (i == n - 1 or not covered[i + 1]):
            pieces.append("</b>")
    return "".join(pieces)
