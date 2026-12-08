from dataclasses import dataclass

DIGITS = "0123456789"


@dataclass
class Frame:
    payload: str
    end: int


def checksum(text):
    return sum(ord(c) * (i + 1) for i, c in enumerate(text)) % 65521


def number(text):
    if 1 <= len(text) <= 9 and all(c in DIGITS for c in text):
        return int(text)
    return -1


class TextCodec:
    """Writes a record as length, check number, payload and a newline, and reads one back."""

    def encode(self, payload):
        return f"{len(payload)}:{checksum(payload)}:{payload}\n"

    def decode(self, data, start):
        a = data.find(":", start)
        if a < 0:
            return None
        length = number(data[start:a])
        b = data.find(":", a + 1)
        if b < 0 or length < 0:
            return None
        total = number(data[a + 1:b])
        end = b + 1 + length
        if total < 0 or end >= len(data) or data[end] != "\n":
            return None
        payload = data[b + 1:end]
        return Frame(payload, end + 1) if checksum(payload) == total else None
