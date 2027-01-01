def divide_into_increasing(nums: list[int], k: int) -> str:
    counts = {}
    most = 0
    need = 0
    for x in nums:
        c = counts.get(x, 0) + 1
        counts[x] = c
        if c > most:
            most = c  # one more copy, one more subsequence
            need = most * k  # and k more places to fill
    return "YES" if need <= len(nums) else "NO"
