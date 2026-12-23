def largest_number(nums: list[int]) -> str:
    parts = [str(n) for n in nums]
    picked = []
    while parts:
        best = 0
        for i in range(1, len(parts)):
            a, b = parts[i], parts[best]
            ab, ba = a + b, b + a  # same length, so the bigger text is the bigger number
            if ab > ba:
                best = i
        picked.append(parts.pop(best))
    joined = "".join(picked)
    return "0" if joined[0] == "0" else joined
