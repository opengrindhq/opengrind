def does_alice_win(s: str) -> bool:
    def winner(rest, mover):
        """Who wins with `rest` left and `mover` to move, when both play as well as they can."""
        if mover == "Alice":
            other, parity = "Bob", 1
        else:
            other, parity = "Alice", 0
        for start in range(len(rest)):
            held = 0  # vowels in rest[start..end]
            for end in range(start, len(rest)):
                if rest[end] in "aeiou":
                    held += 1
                if held % 2 == parity:
                    piece = rest[start : end + 1]
                    after = rest[:start] + rest[end + 1 :]
                    if winner(after, other) == mover:
                        champion = mover
                        return champion
        champion = other
        return champion

    return winner(s, "Alice") == "Alice"
