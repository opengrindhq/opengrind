def num_of_pairs(nums: list[str], target: str) -> int:
    counts = {}
    for text in nums:
        counts[text] = counts.get(text, 0) + 1
    total = 0
    for word in nums:
        rest = ""  # stays empty when word doesn't start the target
        if len(target) > len(word) and target.startswith(word):
            rest = target[len(word):]
            copies = counts.get(rest, 0)
            partners = copies
            if rest == word:
                partners -= 1  # a position cannot pair with itself
            total += partners
    return total
