def largest_number(nums: list[int]) -> str:
    parts = [str(n) for n in nums]
    picked = []
    while parts:
        best = 0
        for i in range(1, len(parts)):
            if parts[i] + parts[best] > parts[best] + parts[i]:
                best = i
        picked.append(parts.pop(best))
    joined = "".join(picked)
    return "0" if joined[0] == "0" else joined
