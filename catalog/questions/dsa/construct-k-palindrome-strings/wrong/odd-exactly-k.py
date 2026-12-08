def can_construct(s: str, k: int) -> bool:
    # Wrong on purpose: wants exactly as many palindromes as there are odd letters.
    odd_letters = set()
    for ch in s:
        if ch in odd_letters:
            odd_letters.remove(ch)
        else:
            odd_letters.add(ch)
    return len(odd_letters) == k
