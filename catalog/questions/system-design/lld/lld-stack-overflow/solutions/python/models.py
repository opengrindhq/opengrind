class Post:
    """Anything a user posts: a question, an answer or a comment."""

    def __init__(self, id, kind, author, text, parent):
        self.id = id
        self.kind = kind
        self.author = author
        self.text = text
        self.parent = parent
        self.comments = []


class Question(Post):
    """A post that keeps its answers and the one that was accepted."""

    def __init__(self, id, author, title):
        super().__init__(id, "question", author, title, "")
        self.answers = []
        self.accepted = None
