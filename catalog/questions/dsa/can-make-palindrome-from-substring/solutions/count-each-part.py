def can_make_pali_queries(s, queries):
    answer = []
    for left, right, k in queries:
        counts = {}
        for ch in s[left:right + 1]:
            counts[ch] = counts.get(ch, 0) + 1
        odd = sum(1 for c in counts.values() if c % 2 == 1)
        answer.append(odd // 2 <= k)
    return answer
