import re


def _tokenize(line: str) -> list[str]:
    return re.findall(r"\d+|[a-z]+|[-+*(),=]", line)


class _Parser:
    # Wrong on purpose: sums are grouped from the right, so a chain of minus signs runs right to left.
    def __init__(self, tokens, env, functions):
        self.tokens = tokens
        self.pos = 0
        self.env = env
        self.functions = functions

    def peek(self):
        return self.tokens[self.pos] if self.pos < len(self.tokens) else ""

    def take(self):
        self.pos += 1
        return self.tokens[self.pos - 1]

    def expr(self):
        value = self.term()
        if self.peek() == "+":
            self.take()
            return value + self.expr()
        if self.peek() == "-":
            self.take()
            return value - self.expr()
        return value

    def term(self):
        value = self.factor()
        while self.peek() == "*":
            self.take()
            value = value * self.factor()
        return value

    def factor(self):
        tok = self.take()
        if tok == "-":
            return -self.factor()
        if tok == "(":
            value = self.expr()
            self.take()
            return value
        if tok.isdigit():
            return int(tok)
        if self.peek() != "(":
            return self.env[tok]
        self.take()
        args = []
        if self.peek() != ")":
            args.append(self.expr())
            while self.peek() == ",":
                self.take()
                args.append(self.expr())
        self.take()
        params, body = self.functions[tok]
        return _Parser(body, dict(zip(params, args)), self.functions).expr()


def run_program(lines: list[str]) -> int:
    functions = {}
    for line in lines[:-1]:
        tokens = _tokenize(line)
        params = []
        i = 3
        while tokens[i] != ")":
            if tokens[i] != ",":
                params.append(tokens[i])
            i += 1
        functions[tokens[1]] = (params, tokens[i + 2:])
    return _Parser(_tokenize(lines[-1]), {}, functions).expr()
