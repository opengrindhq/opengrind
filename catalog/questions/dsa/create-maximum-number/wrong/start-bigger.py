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

    # Take as many digits as possible from the list whose first digit is the bigger one.
    m, n = len(nums1), len(nums2)
    take1 = min(m, k) if nums1[0] >= nums2[0] else max(0, k - n)
    return merge(best_of_length(nums1, take1), best_of_length(nums2, k - take1))
