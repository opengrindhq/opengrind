def find_max_sum(nums1: list[int], nums2: list[int], k: int) -> list[int]:
    answer = []
    for i in range(len(nums1)):
        limit = nums1[i]
        # Only a strictly smaller nums1 value counts, so position i and its ties stay out.
        smaller = sorted((nums2[j] for j in range(len(nums1)) if nums1[j] < limit), reverse=True)
        taken = min(k, len(smaller))
        total = sum(smaller[:taken])
        answer.append(total)
    return answer
