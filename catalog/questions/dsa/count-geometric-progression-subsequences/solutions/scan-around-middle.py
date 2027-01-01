MOD = 1_000_000_007


def count_gp(nums: list[int], ratio: int) -> int:
    total = 0
    for j in range(len(nums)):
        firsts = []
        for i in range(j):
            if nums[i] * ratio == nums[j]:
                firsts.append(i)
        lasts = []
        for k in range(j + 1, len(nums)):
            if nums[k] == nums[j] * ratio:
                lasts.append(k)
        before = len(firsts)
        after = len(lasts)
        made = before * after
        total = (total + made) % MOD
    return total
