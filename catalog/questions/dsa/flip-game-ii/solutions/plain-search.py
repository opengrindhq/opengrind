def can_win(current_state):
    s = list(current_state)

    def first_wins():
        for i in range(len(s) - 1):
            if s[i] == "+" and s[i + 1] == "+":
                s[i] = s[i + 1] = "-"
                opponent_wins = first_wins()
                s[i] = s[i + 1] = "+"
                if not opponent_wins:
                    return True
        return False

    return first_wins()
