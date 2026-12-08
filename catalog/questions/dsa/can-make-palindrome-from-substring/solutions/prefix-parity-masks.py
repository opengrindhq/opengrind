def can_make_pali_queries(s, queries):
    # masks[i] has bit c set when letter c has an odd count in s[0:i].
    masks = [0]
    for ch in s:
        masks.append(masks[-1] ^ (1 << (ord(ch) - ord("a"))))
    answer = []
    for left, right, k in queries:
        odd = bin(masks[right + 1] ^ masks[left]).count("1")
        answer.append(odd // 2 <= k)
    return answer
