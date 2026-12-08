def count_complete_substrings(word: str, k: int) -> int:
    # Wrong on purpose: a step of exactly two counts as a break, but the rule allows it.
    pieces = []
    start = 0
    for i in range(1, len(word) + 1):
        if i == len(word) or abs(ord(word[i]) - ord(word[i - 1])) >= 2:
            pieces.append(word[start:i])
            start = i

    total = 0
    for piece in pieces:
        letters = [ord(ch) - ord("a") for ch in piece]
        distinct = len(set(letters))
        for m in range(1, min(distinct, len(letters) // k) + 1):
            size = m * k
            count = [0] * 26
            good = 0
            for r, c in enumerate(letters):
                count[c] += 1
                if count[c] == k:
                    good += 1
                elif count[c] == k + 1:
                    good -= 1
                if r >= size:
                    d = letters[r - size]
                    if count[d] == k:
                        good -= 1
                    elif count[d] == k + 1:
                        good += 1
                    count[d] -= 1
                if r >= size - 1 and good == m:
                    total += 1
    return total
