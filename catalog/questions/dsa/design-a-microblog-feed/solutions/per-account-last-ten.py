class Microblog:
    def __init__(self):
        self.clock = 0
        self.posts = {}    # user id -> [(clock, post id), ...], oldest first
        self.follows = {}  # user id -> set of followed user ids

    def publish_post(self, user_id, post_id):
        self.clock += 1
        self.posts.setdefault(user_id, []).append((self.clock, post_id))

    def get_feed(self, user_id):
        sources = self.follows.get(user_id, set()) | {user_id}
        candidates = []
        for source in sources:
            own = self.posts.get(source, [])
            start = max(0, len(own) - 10)  # nothing before an account's last ten can be shown
            candidates.extend(own[start:])
        candidates.sort(reverse=True)
        feed = [post_id for _, post_id in candidates[:10]]
        return feed

    def follow(self, follower_id, followee_id):
        self.follows.setdefault(follower_id, set()).add(followee_id)

    def unfollow(self, follower_id, followee_id):
        self.follows.get(follower_id, set()).discard(followee_id)
