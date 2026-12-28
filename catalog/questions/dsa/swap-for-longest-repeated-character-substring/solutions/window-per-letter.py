from collections import Counter


def max_rep_opt1(text: str) -> int:
    total = Counter(text)
    best = 0
    for letter in total:
        copies = total[letter]  # how many of this letter the whole text has
        left = 0
        others = 0  # letters in the window that aren't `letter`
        for right, ch in enumerate(text):
            if ch != letter:
                others += 1
            while others > 1:
                if text[left] != letter:
                    others -= 1
                left += 1
            size = right - left + 1
            length = min(size, copies)  # a swap can't add copies the text doesn't have
            best = max(best, length)
    return best
