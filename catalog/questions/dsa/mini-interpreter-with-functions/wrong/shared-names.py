import re


def _tokenize(line: str) -> list[str]:
    return re.findall(r"\d+|[a-z]+|[-+*(),=]", line)


class _Parser:
    # Wrong on purpose: all calls write into one map of names, so an inner call overwrites the caller's values.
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
        total = self.term()
        while self.peek() in ("+", "-"):
            op = self.take()
            right = self.term()
            total = total + right if op == "+" else total - right
        return total

    def term(self):
        product = self.factor()
        while self.peek() == "*":
            self.take()
            by = self.factor()
            product = product * by
        return product

    def factor(self):
        tok = self.take()
        if tok == "-":
            return -self.factor()
        if tok == "(":
            inside = self.expr()
            self.take()
            return inside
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
        return self.call(tok, args)

    def call(self, name, args):
        params, body = self.functions[name]
        local = self.env
        local.update(zip(params, args))
        result = _Parser(body, local, self.functions).expr()
        return result


def _read_definitions(lines: list[str]) -> dict:
    table = {}
    for line in lines:
        tokens = _tokenize(line)
        params = []
        i = 3
        while tokens[i] != ")":
            if tokens[i] != ",":
                params.append(tokens[i])
            i += 1
        table[tokens[1]] = (params, tokens[i + 2:])
    return table


def run_program(lines: list[str]) -> int:
    functions = _read_definitions(lines[:-1])
    last = _tokenize(lines[-1])
    main = _Parser(last, {}, functions)
    answer = main.expr()
    return answer
