def find_numbers(nums: list[int]) -> list[int]:
    kept = []
    for n in nums:
        digits = set(str(n))
        missing = [d for d in '123' if d not in digits]
        if not missing:
            at = 0
            while at < len(kept) and kept[at] != n:
                at += 1
            if at == len(kept):
                kept.append(n)
    answer = sorted(kept)
    return answer
