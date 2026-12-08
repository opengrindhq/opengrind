class Everyone:
    """Anyone may see the post."""

    def allows(self, viewer, author):
        return True


class Followers:
    """Only members who follow the author now may see the post."""

    def allows(self, viewer, author):
        return author.name in viewer.following


class OnlyMe:
    """Nobody but the author may see the post."""

    def allows(self, viewer, author):
        return False


AUDIENCES = {"public": Everyone(), "followers": Followers(), "private": OnlyMe()}
