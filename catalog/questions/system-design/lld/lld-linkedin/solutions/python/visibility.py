class Anyone:
    """Any member may look."""

    def allows(self, viewer, owner, relationships):
        return True


class ConnectionsOnly:
    """Only members connected to the owner may look."""

    def allows(self, viewer, owner, relationships):
        return relationships.connected(viewer, owner)


class OnlyMe:
    """Nobody but the owner may look."""

    def allows(self, viewer, owner, relationships):
        return False


VISIBILITIES = {"public": Anyone(), "connections": ConnectionsOnly(), "private": OnlyMe()}


def named(level):
    """The rule with this name, or None if there is none."""
    return VISIBILITIES.get(level)
