from forum import Forum


class QaSite:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self):
        self.forum = Forum()

    def post_question(self, author, title):
        return self._id(self.forum.ask_question(author, title))

    def post_answer(self, author, question, body):
        return self._id(self.forum.answer(author, question, body))

    def answers(self, question):
        return self._ids(self.forum.answers_of(question))

    def vote(self, user, post, value):
        return self.forum.vote(user, post, value)

    def unvote(self, user, post):
        return self.forum.unvote(user, post)

    def score(self, post):
        return self.forum.score(post)

    def ranked_answers(self, question):
        return self._ids(self.forum.ranked_answers_of(question))

    def accept(self, user, answer):
        return self.forum.accept(user, answer)

    def post_comment(self, author, post, body):
        return self._id(self.forum.comment(author, post, body))

    def comments(self, post):
        return self._ids(self.forum.comments_of(post))

    @staticmethod
    def _id(post):
        return "" if post is None else post.id

    @staticmethod
    def _ids(posts):
        return [post.id for post in posts]
