def can_make_pali_queries(s, queries):
    # Wrong on purpose: charges one change per odd letter, when one change can fix two.
    masks = [0]
    for ch in s:
        masks.append(masks[-1] ^ (1 << (ord(ch) - ord("a"))))
    answer = []
    for left, right, k in queries:
        odd = bin(masks[right + 1] ^ masks[left]).count("1")
        answer.append(odd <= k)
    return answer
