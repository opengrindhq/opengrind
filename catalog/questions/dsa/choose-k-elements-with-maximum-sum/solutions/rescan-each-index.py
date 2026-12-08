def find_max_sum(nums1: list[int], nums2: list[int], k: int) -> list[int]:
    answer = []
    for i in range(len(nums1)):
        smaller = sorted((nums2[j] for j in range(len(nums1)) if nums1[j] < nums1[i]), reverse=True)
        answer.append(sum(smaller[:k]))
    return answer
