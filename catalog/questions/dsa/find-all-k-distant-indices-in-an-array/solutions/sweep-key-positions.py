def find_k_distant_indices(nums: list[int], key: int, k: int) -> list[int]:
    key_positions = [j for j, x in enumerate(nums) if x == key]
    answer = []
    p = 0
    for i in range(len(nums)):
        while p < len(key_positions) and key_positions[p] < i - k:
            p += 1
        if p < len(key_positions) and key_positions[p] <= i + k:
            answer.append(i)
    return answer
