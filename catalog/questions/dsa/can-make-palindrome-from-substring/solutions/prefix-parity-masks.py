def can_make_pali_queries(s: str, queries: list[list[int]]) -> list[bool]:
    # masks[i] has one bit for each letter: 1 when that letter is odd among the first i letters.
    masks = [0]
    for i, ch in enumerate(s):
        bit = 1 << (ord(ch) - ord("a"))
        mask = masks[i] ^ bit
        masks.append(mask)
    answer = []
    for left, right, k in queries:
        before = masks[left]
        through = masks[right + 1]
        differ = before ^ through
        odd = bin(differ).count("1")
        changes = odd // 2
        answer.append(changes <= k)
    return answer
