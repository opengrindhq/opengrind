def check_almost_equivalent(word1: str, word2: str) -> bool:
    # Wrong on purpose: only letters that appear in the first word are compared.
    for ch in set(word1):
        if abs(word1.count(ch) - word2.count(ch)) > 3:
            return False
    return True
