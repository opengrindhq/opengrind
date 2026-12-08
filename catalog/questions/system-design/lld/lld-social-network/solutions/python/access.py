class Access:
    """The one gate that says whether a member may see a post."""

    def can_see(self, viewer, post):
        author = post.author
        if viewer is author:
            return True
        if author.name in viewer.blocked or viewer.name in author.blocked:
            return False
        return post.audience.allows(viewer, author)
