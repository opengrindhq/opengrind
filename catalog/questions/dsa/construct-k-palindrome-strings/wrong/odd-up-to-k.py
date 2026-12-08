def can_construct(s: str, k: int) -> bool:
    # Wrong on purpose: forgets that k can't be more than the number of letters.
    odd_letters = set()
    for ch in s:
        if ch in odd_letters:
            odd_letters.remove(ch)
        else:
            odd_letters.add(ch)
    return len(odd_letters) <= k
