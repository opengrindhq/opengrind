from network import Network


class SocialNetwork:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self):
        self.network = Network()

    def add_user(self, name):
        return self.network.add_user(name)

    def follow(self, follower, followee):
        return self.network.follow(follower, followee)

    def unfollow(self, follower, followee):
        return self.network.unfollow(follower, followee)

    def follower_count(self, user):
        return self.network.follower_count(user)

    def post(self, author, text, at):
        return self._post_id(self.network.publish(author, "text", text, at))

    def feed(self, user, limit):
        return self.network.feed(user, limit)

    def set_visibility(self, user, level):
        return self.network.set_visibility(user, level)

    def can_see(self, viewer, post_id):
        return self.network.can_see(viewer, post_id)

    def post_of(self, author, kind, content, at):
        return self._post_id(self.network.publish(author, kind, content, at))

    def describe(self, viewer, post_id):
        line = self.network.describe(viewer, post_id)
        return "" if line is None else line

    def block(self, user, other):
        return self.network.block(user, other)

    @staticmethod
    def _post_id(post):
        return "" if post is None else post.id
