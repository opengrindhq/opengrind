from models import Post, Question
from ranking import Ranking
from votes import Votes


class Forum:
    """Owns every post and decides what each request may do."""

    def __init__(self):
        self.posts = {}
        self.questions = {}
        self.made = {}
        self.votes = Votes()
        self.ranking = Ranking()

    def _next_id(self, prefix):
        self.made[prefix] = self.made.get(prefix, 0) + 1
        return f"{prefix}-{self.made[prefix]}"

    def ask_question(self, author, title):
        if not author or not title:
            return None
        question = Question(self._next_id("Q"), author, title)
        self.posts[question.id] = question
        self.questions[question.id] = question
        return question

    def answer(self, author, question_id, body):
        question = self.questions.get(question_id)
        if question is None or not author or not body:
            return None
        answer = Post(self._next_id("A"), "answer", author, body, question.id)
        self.posts[answer.id] = answer
        question.answers.append(answer)
        return answer

    def comment(self, author, parent_id, body):
        parent = self.posts.get(parent_id)
        if parent is None or parent.kind == "comment" or not author or not body:
            return None
        comment = Post(self._next_id("C"), "comment", author, body, parent.id)
        self.posts[comment.id] = comment
        parent.comments.append(comment)
        return comment

    def answers_of(self, question_id):
        question = self.questions.get(question_id)
        return [] if question is None else list(question.answers)

    def ranked_answers_of(self, question_id):
        question = self.questions.get(question_id)
        return [] if question is None else self.ranking.rank(question, self.votes)

    def comments_of(self, post_id):
        post = self.posts.get(post_id)
        return [] if post is None else list(post.comments)

    def vote(self, user, post_id, value):
        post = self.posts.get(post_id)
        if post is None or not user or value not in (1, -1) or post.author == user:
            return False
        return self.votes.cast(user, post_id, value)

    def unvote(self, user, post_id):
        return self.votes.retract(user, post_id)

    def score(self, post_id):
        return self.votes.score(post_id)

    def accept(self, user, answer_id):
        answer = self.posts.get(answer_id)
        if answer is None or answer.kind != "answer" or not user:
            return False
        question = self.questions[answer.parent]
        if question.author != user or question.accepted is answer:
            return False
        question.accepted = answer
        return True
