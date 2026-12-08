from dataclasses import dataclass


@dataclass(frozen=True)
class Song:
    """One song, with what a rule may ask about it."""

    id: str
    genre: str
    language: str
