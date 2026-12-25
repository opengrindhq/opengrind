def can_construct(s: str, k: int) -> bool:
    odd_letters = set()
    for ch in s:
        # A letter seen again cancels out, so only letters with an odd count stay in the set.
        if ch in odd_letters:
            odd_letters.remove(ch)
        else:
            odd_letters.add(ch)
    fewest = len(odd_letters)  # each palindrome has room for one letter without a partner
    most = len(s)  # each palindrome needs at least one letter
    return fewest <= k <= most
