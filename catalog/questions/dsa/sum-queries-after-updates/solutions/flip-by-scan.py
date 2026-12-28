def handle_query(nums1: list[int], nums2: list[int], queries: list[list[int]]) -> list[int]:
    bits = list(nums1)
    ones = sum(bits)
    total = sum(nums2)
    answers = []
    for kind, a, b in queries:
        if kind == 1:
            for i in range(a, b + 1):
                if bits[i]:
                    ones -= 1
                else:
                    ones += 1
                bits[i] ^= 1
        elif kind == 2:
            growth = a * ones
            total += growth
        else:
            answers.append(total)
    return answers
