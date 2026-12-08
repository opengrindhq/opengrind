from collections import Counter


def max_rep_opt1(text: str) -> int:
    # Wrong on purpose: the window's length is reported without checking the letter's total count.
    total = Counter(text)
    best = 0
    for letter in total:
        left = 0
        others = 0
        for right, ch in enumerate(text):
            if ch != letter:
                others += 1
            while others > 1:
                if text[left] != letter:
                    others -= 1
                left += 1
            best = max(best, right - left + 1)
    return best
