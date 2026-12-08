from dataclasses import dataclass


@dataclass
class Pending:
    masks: dict  # word number -> the bits the item needs in it
    seen: dict  # word number -> the word's value when the add began
