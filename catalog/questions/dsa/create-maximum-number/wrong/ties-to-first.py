def max_number(nums1: list[int], nums2: list[int], k: int) -> list[int]:
    def best_of_length(digits, length):
        drop = len(digits) - length
        stack = []
        for d in digits:
            while drop and stack and stack[-1] < d:
                stack.pop()
                drop -= 1
            stack.append(d)
        return stack[:length]

    def merge(a, b):
        # Compares only the next digit of each list; on a tie the first list always goes first.
        out = []
        i = j = 0
        while i < len(a) or j < len(b):
            if j == len(b) or (i < len(a) and a[i] >= b[j]):
                out.append(a[i])
                i += 1
            else:
                out.append(b[j])
                j += 1
        return out

    best = []
    for take1 in range(max(0, k - len(nums2)), min(len(nums1), k) + 1):
        best = max(best, merge(best_of_length(nums1, take1), best_of_length(nums2, k - take1)))
    return best
