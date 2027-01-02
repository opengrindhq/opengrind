def first_longest_even_word(text: str) -> str:
    # Wrong on purpose: it takes the longest word of all, and only then asks whether its length is even.
    longest = max(text.split(), key=len, default="")
    return longest if longest and len(longest) % 2 == 0 else "00"
