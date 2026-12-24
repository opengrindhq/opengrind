def max_number(nums1: list[int], nums2: list[int], k: int) -> list[int]:
    def best_of_length(digits, length):
        # A bigger digit takes smaller ones off the end, as long as there are digits to spare.
        spare = len(digits) - length
        stack = []
        for d in digits:
            while spare and stack and stack[-1] < d:
                stack.pop()
                spare -= 1
            stack.append(d)
        return stack[:length]

    def merge(a, b):
        # Always take from the side whose remaining digits read as the bigger number.
        out = []
        i = j = 0
        while i < len(a) or j < len(b):
            if a[i:] > b[j:]:
                out.append(a[i])
                i += 1
            else:
                out.append(b[j])
                j += 1
        return out

    best = []
    for take1 in range(max(0, k - len(nums2)), min(len(nums1), k) + 1):
        pick1 = best_of_length(nums1, take1)
        pick2 = best_of_length(nums2, k - take1)
        candidate = merge(pick1, pick2)
        best = max(best, candidate)
    return best
