def join_by_overlap(str1: str, str2: str) -> str:
    # Wrong on purpose: a tie sends str2 first.
    def overlap(a, b):
        for k in range(min(len(a), len(b)), -1, -1):
            if a[len(a) - k:] == b[:k]:
                return k
    first = overlap(str1, str2)
    second = overlap(str2, str1)
    return str1 + str2 if first > second else str2 + str1
