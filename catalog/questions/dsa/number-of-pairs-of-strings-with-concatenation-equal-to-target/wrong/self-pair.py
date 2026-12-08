def num_of_pairs(nums: list[str], target: str) -> int:
    # Wrong on purpose: for each word that starts the target, counts every word equal to the rest of it,
    # including the word itself when the rest equals it.
    counts = {}
    for word in nums:
        counts[word] = counts.get(word, 0) + 1
    total = 0
    for word in nums:
        if len(target) > len(word) and target.startswith(word):
            total += counts.get(target[len(word):], 0)
    return total
