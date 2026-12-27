def can_make_pali_queries(s: str, queries: list[list[int]]) -> list[bool]:
    answer = []
    for left, right, k in queries:
        counts = {}
        for ch in s[left:right + 1]:
            counts[ch] = counts.get(ch, 0) + 1
        odd = 0
        for count in counts.values():
            odd += count % 2
        changes = odd // 2
        answer.append(changes <= k)
    return answer
