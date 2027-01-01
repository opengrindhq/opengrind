def find_k_distant_indices(nums: list[int], key: int, k: int) -> list[int]:
    n = len(nums)
    answer = []
    for i in range(n):
        start = max(0, i - k)
        end = min(n - 1, i + k)
        for j in range(start, end + 1):
            if nums[j] == key:
                answer.append(i)
                break
    return answer
