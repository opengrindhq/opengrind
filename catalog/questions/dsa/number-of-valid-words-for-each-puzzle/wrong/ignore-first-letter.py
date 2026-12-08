def find_num_of_valid_words(words: list[str], puzzles: list[str]) -> list[int]:
    # Wrong on purpose: the first letter of the puzzle is never required to appear in the word.
    answer = []
    for puzzle in puzzles:
        allowed = set(puzzle)
        answer.append(sum(1 for word in words if set(word) <= allowed))
    return answer
