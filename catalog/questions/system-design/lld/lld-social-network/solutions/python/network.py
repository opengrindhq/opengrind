from access import Access
from audiences import AUDIENCES
from feed import Feed
from kinds import KINDS
from models import Post, User


class Network:
    """Holds the members and the posts, and checks every request before it changes anything."""

    def __init__(self):
        self.users = {}
        self.posts = {}
        self.access = Access()
        self.feed_builder = Feed()
        self.count = 0

    def add_user(self, name):
        if not name or name in self.users:
            return False
        self.users[name] = User(name, AUDIENCES["public"])
        return True

    def follow(self, follower, followee):
        a, b = self.users.get(follower), self.users.get(followee)
        if a is None or b is None or a is b or followee in a.following:
            return False
        if followee in a.blocked or follower in b.blocked:
            return False
        a.following.add(followee)
        return True

    def unfollow(self, follower, followee):
        a = self.users.get(follower)
        if a is None or followee not in a.following:
            return False
        a.following.remove(followee)
        return True

    def follower_count(self, user):
        return sum(1 for u in self.users.values() if user in u.following)

    def publish(self, author, kind_name, content, at):
        user = self.users.get(author)
        kind = KINDS.get(kind_name)
        if user is None or kind is None or not kind.valid(content):
            return None
        self.count += 1
        post = Post(f"P-{self.count}", self.count, user, kind, content, user.audience, at)
        self.posts[post.id] = post
        user.posts.append(post)
        return post

    def set_visibility(self, user, level):
        member = self.users.get(user)
        audience = AUDIENCES.get(level)
        if member is None or audience is None:
            return False
        member.audience = audience
        return True

    def can_see(self, viewer, post_id):
        member = self.users.get(viewer)
        post = self.posts.get(post_id)
        return member is not None and post is not None and self.access.can_see(member, post)

    def describe(self, viewer, post_id):
        if not self.can_see(viewer, post_id):
            return None
        post = self.posts[post_id]
        return post.kind.describe(post.content)

    def feed(self, user, limit):
        member = self.users.get(user)
        if member is None:
            return []
        return self.feed_builder.build(member, self.users, self.access, limit)

    def block(self, user, other):
        a, b = self.users.get(user), self.users.get(other)
        if a is None or b is None or a is b or other in a.blocked:
            return False
        a.blocked.add(other)
        a.following.discard(other)
        b.following.discard(user)
        return True
