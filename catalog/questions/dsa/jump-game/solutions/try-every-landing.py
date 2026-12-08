def can_jump(nums: list[int]) -> bool:
    last = len(nums) - 1
    seen = {0}
    to_visit = [0]
    while to_visit:
        i = to_visit.pop()
        if i == last:
            return True
        for step in range(1, nums[i] + 1):
            j = i + step
            if j > last:
                break
            if j not in seen:
                seen.add(j)
                to_visit.append(j)
    return False
