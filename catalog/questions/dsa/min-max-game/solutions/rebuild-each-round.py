def min_max_game(nums: list[int]) -> int:
    kept = nums
    while len(kept) > 1:
        current = kept
        kept = []
        pairs = len(current) // 2
        for i in range(pairs):
            left, right = current[2 * i], current[2 * i + 1]
            parity = i % 2
            kept.append(min(left, right) if parity == 0 else max(left, right))
    return kept[0]
