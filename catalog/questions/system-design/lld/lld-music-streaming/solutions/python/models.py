from dataclasses import dataclass


@dataclass(frozen=True)
class Song:
    id: str
    artist: str
    album: str
