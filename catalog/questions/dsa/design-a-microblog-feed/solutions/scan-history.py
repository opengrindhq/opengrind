class Microblog:
    def __init__(self):
        self.history = []  # (post id, author) in publishing order
        self.follows = {}  # user id -> set of followed user ids

    def publish_post(self, user_id, post_id):
        self.history.append((post_id, user_id))

    def get_feed(self, user_id):
        wanted = self.follows.get(user_id, set()) | {user_id}
        feed = []
        for i in range(len(self.history) - 1, -1, -1):  # from the newest post back
            post_id, author = self.history[i]
            if author in wanted:
                feed.append(post_id)
                if len(feed) == 10:
                    break
        return feed

    def follow(self, follower_id, followee_id):
        self.follows.setdefault(follower_id, set()).add(followee_id)

    def unfollow(self, follower_id, followee_id):
        self.follows.get(follower_id, set()).discard(followee_id)
