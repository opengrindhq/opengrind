def check_almost_equivalent(word1: str, word2: str) -> bool:
    # Wrong on purpose: only letters that appear in the first word are compared.
    letters = sorted(set(word1))
    for ch in letters:
        in_word1 = word1.count(ch)
        in_word2 = word2.count(ch)
        gap = abs(in_word1 - in_word2)
        if gap > 3:
            return False
    return True
