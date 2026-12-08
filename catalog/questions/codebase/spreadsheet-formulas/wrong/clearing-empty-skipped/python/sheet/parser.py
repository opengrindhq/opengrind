"""Builds a tree from a formula's tokens.

    expression := term (("+" | "-") term)*
    term       := factor (("*" | "/") factor)*
    factor     := number | address | "-" factor | "(" expression ")" | function "(" argument ("," argument)* ")"
    argument   := range | expression
"""
from dataclasses import dataclass

from . import addresses, values
from .tokens import CLOSE, COMMA, NAME, NUMBER, OPEN, OPERATOR, RANGE, TokenError, tokenize

FUNCTIONS = ("SUM", "MIN", "MAX")


@dataclass(frozen=True)
class Number:
    value: float


@dataclass(frozen=True)
class Error:
    value: str


@dataclass(frozen=True)
class Ref:
    column: int
    row: int


@dataclass(frozen=True)
class Range:
    first: tuple
    last: tuple


@dataclass(frozen=True)
class Negate:
    operand: object


@dataclass(frozen=True)
class Binary:
    op: str
    left: object
    right: object


@dataclass(frozen=True)
class Call:
    function: str
    args: tuple


class ParseError(ValueError):
    pass


def parse(text):
    """The tree of a formula's text, written without its leading =."""
    try:
        tokens = tokenize(text)
    except TokenError as e:
        raise ParseError(str(e)) from e
    reader = _Reader(tokens)
    tree = reader.expression()
    if reader.peek() is not None:
        raise ParseError(f"unexpected {reader.peek().text!r}")
    return tree


class _Reader:
    def __init__(self, tokens):
        self.tokens = tokens
        self.at = 0

    def peek(self):
        return self.tokens[self.at] if self.at < len(self.tokens) else None

    def take(self, kind=None):
        token = self.peek()
        if token is None or (kind is not None and token.kind != kind):
            raise ParseError(f"expected {kind or 'more'}")
        self.at += 1
        return token

    def at_operator(self, ops):
        token = self.peek()
        return token is not None and token.kind == OPERATOR and token.text in ops

    def expression(self):
        tree = self.term()
        while self.at_operator("+-"):
            op = self.take().text
            tree = Binary(op, tree, self.term())
        return tree

    def term(self):
        tree = self.factor()
        while self.at_operator("*/"):
            op = self.take().text
            tree = Binary(op, tree, self.factor())
        return tree

    def factor(self):
        token = self.take()
        if token.kind == NUMBER:
            number = values.parse_number(token.text)
            if number is None:
                raise ParseError(f"bad number {token.text!r}")
            return Number(number)
        if token.kind == OPERATOR and token.text == "-":
            return Negate(self.factor())
        if token.kind == OPEN:
            tree = self.expression()
            self.take(CLOSE)
            return tree
        if token.kind == NAME:
            nxt = self.peek()
            if nxt is not None and nxt.kind == OPEN:
                return self.call(token.text)
            return reference(token.text)
        raise ParseError(f"unexpected {token.text!r}")

    def call(self, function):
        if function not in FUNCTIONS:
            raise ParseError(f"unknown function {function}")
        self.take(OPEN)
        args = [self.argument()]
        while self.peek() is not None and self.peek().kind == COMMA:
            self.take()
            args.append(self.argument())
        self.take(CLOSE)
        return Call(function, tuple(args))

    def argument(self):
        token = self.peek()
        if token is not None and token.kind == RANGE:
            self.take()
            first, _, last = token.text.partition(":")
            a, b = addresses.parse(first), addresses.parse(last)
            if a is None or b is None:
                return Error(values.REF)
            return Range(a, b)
        return self.expression()


def cells_read(tree):
    """The names of every cell a tree reads, ranges included. A stack, not recursion, so any formula fits."""
    names = set()
    stack = [tree]
    while stack:
        node = stack.pop()
        if isinstance(node, Ref):
            names.add(addresses.name(node.column, node.row))
        elif isinstance(node, Range):
            names.update(addresses.cells_between(node.first, node.last))
        elif isinstance(node, Negate):
            stack.append(node.operand)
        elif isinstance(node, Binary):
            stack.extend((node.left, node.right))
        elif isinstance(node, Call):
            stack.extend(node.args)
    return names


def reference(name):
    """A tree for one cell's address, or #REF! when the address can't be in the sheet."""
    where = addresses.parse(name)
    return Error(values.REF) if where is None else Ref(*where)
