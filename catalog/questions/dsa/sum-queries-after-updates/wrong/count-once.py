def handle_query(nums1: list[int], nums2: list[int], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: the count of 1s is taken once, before any flip.
    bits = list(nums1)
    ones = sum(bits)
    total = sum(nums2)
    answers = []
    for kind, a, b in queries:
        if kind == 1:
            for i in range(a, b + 1):
                bits[i] ^= 1
        elif kind == 2:
            total += a * ones
        else:
            answers.append(total)
    return answers
