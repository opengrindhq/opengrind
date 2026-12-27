def find_num_of_valid_words(words: list[str], puzzles: list[str]) -> list[int]:
    def letter_mask(text: str) -> int:
        mask = 0
        for ch in set(text):
            mask |= 1 << (ord(ch) - ord("a"))
        return mask

    counts = {}
    for word in words:
        mask = letter_mask(word)
        copies = counts.get(mask, 0) + 1
        counts[mask] = copies

    answer = []
    for puzzle in puzzles:
        first = 1 << (ord(puzzle[0]) - ord("a"))
        rest = letter_mask(puzzle[1:])
        total = 0
        sub = rest
        while True:
            candidate = sub | first
            if candidate in counts:
                found = counts[candidate]
                total += found
            if sub == 0:
                break
            sub = (sub - 1) & rest
        answer.append(total)
    return answer
