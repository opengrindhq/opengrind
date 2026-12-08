def find_k_distant_indices(nums: list[int], key: int, k: int) -> list[int]:
    n = len(nums)
    answer = []
    for i in range(n):
        for j in range(max(0, i - k), min(n, i + k + 1)):
            if nums[j] == key:
                answer.append(i)
                break
    return answer
