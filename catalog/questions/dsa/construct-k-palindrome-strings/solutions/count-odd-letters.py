def can_construct(s: str, k: int) -> bool:
    odd_letters = set()
    for ch in s:
        # A letter seen again cancels out, so only letters with an odd count stay in the set.
        if ch in odd_letters:
            odd_letters.remove(ch)
        else:
            odd_letters.add(ch)
    # Each palindrome holds at most one unpaired letter, and each palindrome needs at least one letter.
    return len(odd_letters) <= k <= len(s)
