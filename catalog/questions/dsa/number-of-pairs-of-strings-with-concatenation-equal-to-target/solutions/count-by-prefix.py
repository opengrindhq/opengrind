def num_of_pairs(nums: list[str], target: str) -> int:
    counts = {}
    for word in nums:
        counts[word] = counts.get(word, 0) + 1
    total = 0
    for word in nums:
        if len(target) > len(word) and target.startswith(word):
            rest = target[len(word):]
            total += counts.get(rest, 0)
            if rest == word:
                total -= 1  # a position cannot pair with itself
    return total
