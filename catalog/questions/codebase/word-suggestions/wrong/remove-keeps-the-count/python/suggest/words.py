"""Which words the service takes, and how what people type is matched against them.

Words come from the search box as people typed them. The service keeps one spelling of each, in lower
case, so the box always shows the same word however it was first typed.
"""
import re

MAX_LENGTH = 40

_WORD = re.compile(r"[A-Za-z0-9][A-Za-z0-9 -]*")
_TYPED = re.compile(r"[A-Za-z0-9 -]*")


def clean(text):
    """The word as the service keeps it, or None when text is not a word the service takes."""
    if not isinstance(text, str) or len(text) > MAX_LENGTH:
        return None
    if not _WORD.fullmatch(text):
        return None
    return text.lower()


def clean_prefix(text):
    """What has been typed so far, ready to compare with kept words, or None when nothing can match it."""
    if not isinstance(text, str) or len(text) > MAX_LENGTH:
        return None
    if not _TYPED.fullmatch(text):
        return None
    return text.lower()


def shorten(word, width):
    """The word cut to fit a column of the support console."""
    if len(word) <= width:
        return word
    return word[: width - 1] + "~"
