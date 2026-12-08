def can_make_pali_queries(s, queries):
    # Wrong on purpose: the right end mask is taken one position early, so the last letter of the part is skipped.
    masks = [0]
    for ch in s:
        masks.append(masks[-1] ^ (1 << (ord(ch) - ord("a"))))
    answer = []
    for left, right, k in queries:
        odd = bin(masks[right] ^ masks[left]).count("1")
        answer.append(odd // 2 <= k)
    return answer
