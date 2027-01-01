def find_k_distant_indices(nums: list[int], key: int, k: int) -> list[int]:
    n = len(nums)
    key_positions = [j for j, x in enumerate(nums) if x == key]
    answer = []
    p = 0
    for i in range(n):
        start = max(0, i - k)
        end = min(n - 1, i + k)
        while p < len(key_positions) and key_positions[p] < start:
            p += 1
        if p < len(key_positions) and key_positions[p] <= end:
            answer.append(i)
    return answer
