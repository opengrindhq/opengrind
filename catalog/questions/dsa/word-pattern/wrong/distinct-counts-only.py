def word_pattern(pattern: str, s: str) -> bool:
    # Wrong on purpose: only the number of distinct letters and distinct words is compared.
    words = s.split(" ")
    if len(words) != len(pattern):
        return False
    return len(set(pattern)) == len(set(words))
