class Parser {
    constructor(tokens, env, fns) {
        this.tokens = tokens;
        this.pos = 0;
        this.env = env;
        this.fns = fns;
    }

    peek() {
        return this.pos < this.tokens.length ? this.tokens[this.pos] : "";
    }

    take() {
        return this.tokens[this.pos++];
    }

    expr() {
        let value = this.term();
        while (this.peek() === "+" || this.peek() === "-") {
            const op = this.take();
            const right = this.term();
            value = op === "+" ? value + right : value - right;
        }
        return value;
    }

    term() {
        let value = this.factor();
        while (this.peek() === "*") {
            this.take();
            value = value * this.factor();
        }
        return value;
    }

    factor() {
        const tok = this.take();
        if (tok === "-") return -this.factor();
        if (tok === "(") {
            const value = this.expr();
            this.take();
            return value;
        }
        if (/^[0-9]/.test(tok)) return Number(tok);
        if (this.peek() !== "(") return this.env.get(tok);
        this.take();
        const args = [];
        if (this.peek() !== ")") {
            args.push(this.expr());
            while (this.peek() === ",") {
                this.take();
                args.push(this.expr());
            }
        }
        this.take();
        const fn = this.fns.get(tok);
        const local = new Map();
        fn.params.forEach((p, i) => local.set(p, args[i]));
        return new Parser(fn.body, local, this.fns).expr();
    }
}

function tokenize(line) {
    const out = [];
    let i = 0;
    while (i < line.length) {
        const c = line[i];
        if (c === " ") {
            i++;
            continue;
        }
        let j = i + 1;
        if (/[0-9]/.test(c)) {
            while (j < line.length && /[0-9]/.test(line[j])) j++;
        } else if (/[a-z]/.test(c)) {
            while (j < line.length && /[a-z]/.test(line[j])) j++;
        }
        out.push(line.slice(i, j));
        i = j;
    }
    return out;
}

function runProgram(lines) {
    const fns = new Map();
    for (let k = 0; k < lines.length - 1; k++) {
        const t = tokenize(lines[k]);
        const params = [];
        let i = 3;
        while (t[i] !== ")") {
            if (t[i] !== ",") params.push(t[i]);
            i++;
        }
        fns.set(t[1], { params, body: t.slice(i + 2) });
    }
    return new Parser(tokenize(lines[lines.length - 1]), new Map(), fns).expr();
}
