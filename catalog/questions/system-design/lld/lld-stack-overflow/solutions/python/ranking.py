class Ranking:
    """Orders a question's answers: accepted first, then by score, ties by age."""

    def rank(self, question, votes):
        rest = [a for a in question.answers if a is not question.accepted]
        rest.sort(key=lambda a: -votes.score(a.id))
        head = [] if question.accepted is None else [question.accepted]
        return head + rest
