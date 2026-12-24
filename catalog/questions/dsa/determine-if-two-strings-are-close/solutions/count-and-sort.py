def count_letters(word: str) -> dict[str, int]:
    count = {}
    for letter in word:
        count[letter] = count.get(letter, 0) + 1
    return count


def close_strings(word1: str, word2: str) -> bool:
    count1 = count_letters(word1)
    count2 = count_letters(word2)
    same_letters = set(count1) == set(count2)
    if not same_letters:
        return False  # no move brings in a letter the word doesn't have
    # An exchange trades counts between letters, so which letter owns a count doesn't matter.
    sorted1 = sorted(count1.values())
    sorted2 = sorted(count2.values())
    same_counts = sorted1 == sorted2
    return same_counts
