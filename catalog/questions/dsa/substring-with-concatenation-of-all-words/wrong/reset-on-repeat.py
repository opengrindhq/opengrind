from collections import Counter


def find_substring(s: str, words: list[str]) -> list[int]:
    # Wrong on purpose: a repeated word empties the whole window instead of dropping pieces from the left.
    k = len(words[0])
    m = len(words)
    want = Counter(words)
    result = []
    for offset in range(k):
        seen = Counter()
        left = offset
        count = 0
        for right in range(offset, len(s) - k + 1, k):
            piece = s[right : right + k]
            if piece not in want:
                seen.clear()
                count = 0
                left = right + k
                continue
            seen[piece] += 1
            count += 1
            if seen[piece] > want[piece]:
                seen.clear()
                seen[piece] = 1
                count = 1
                left = right
            if count == m:
                result.append(left)
                seen[s[left : left + k]] -= 1
                count -= 1
                left += k
    return result
