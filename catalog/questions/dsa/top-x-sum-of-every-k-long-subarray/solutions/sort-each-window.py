from collections import Counter


def find_x_sum(nums: list[int], k: int, x: int) -> list[int]:
    out = []
    for i in range(len(nums) - k + 1):
        counts = Counter(nums[i:i + k])
        keep = sorted(counts, key=lambda v: (counts[v], v), reverse=True)[:x]
        out.append(sum(v * counts[v] for v in keep))
    return out
