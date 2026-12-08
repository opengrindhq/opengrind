class Feed:
    """Builds a feed when it is asked for: gathers, filters through the gate, sorts and cuts."""

    def build(self, viewer, users, access, limit):
        if limit <= 0:
            return []
        authors = [viewer] + [users[name] for name in viewer.following]
        seen = [post for author in authors for post in author.posts if access.can_see(viewer, post)]
        seen.sort(key=lambda post: (-post.at, -post.number))
        return [post.id for post in seen[:limit]]
