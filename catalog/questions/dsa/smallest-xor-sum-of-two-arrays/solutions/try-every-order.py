def smallest_xor_sum(nums1: list[int], nums2: list[int]) -> int:
    n = len(nums1)
    used = [False] * n
    order = [0] * n       # order[i]: the nums2 value paired with nums1[i]
    added = [0] * n       # added[i]: the XOR of that pair
    sums = [0] * (n + 1)  # sums[i]: the total of the first i pairs
    best = [float("inf")]

    def place(i: int) -> None:
        if i == n:
            total = sums[n]
            least = min(best[0], total)
            best[0] = least
            return
        for j in range(n):
            if not used[j]:
                used[j] = True
                order[i] = nums2[j]
                added[i] = nums1[i] ^ nums2[j]
                sums[i + 1] = sums[i] + added[i]
                place(i + 1)
                used[j] = False

    place(0)
    return best[0]
