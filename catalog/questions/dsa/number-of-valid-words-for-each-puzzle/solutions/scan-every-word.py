def find_num_of_valid_words(words: list[str], puzzles: list[str]) -> list[int]:
    answer = []
    for puzzle in puzzles:
        first = puzzle[0]
        allowed = set(puzzle)
        count = 0
        for word in words:
            if first in word and set(word) <= allowed:
                count += 1
        answer.append(count)
    return answer
