"""Player ids: which names the board takes, and how two of them compare.

The game client sends a player's id with every score. Ids are compared exactly as sent, so "Ana"
and "ana" are two players. Keeping one player on one id is the game's job, not the board's.
"""
import re

MAX_LENGTH = 20
_ID = re.compile(r"[A-Za-z0-9_-]+")


def is_valid(name):
    """True for an id of 1 to 20 letters, digits, underscores or hyphens."""
    return isinstance(name, str) and 0 < len(name) <= MAX_LENGTH and _ID.fullmatch(name) is not None


def shorten(name, width=12):
    """The id cut to fit a column of the support console."""
    if len(name) <= width:
        return name
    return name[: width - 1] + "~"
