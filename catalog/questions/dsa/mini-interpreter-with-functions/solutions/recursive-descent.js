class Parser {
    constructor(tokens, env, functions) {
        this.tokens = tokens;
        this.pos = 0;
        this.env = env;
        this.functions = functions;
    }

    peek() {
        return this.pos < this.tokens.length ? this.tokens[this.pos] : "";
    }

    take() {
        return this.tokens[this.pos++];
    }

    expr() {
        let total = this.term();
        while (this.peek() === "+" || this.peek() === "-") {
            const op = this.take();
            const right = this.term();
            total = op === "+" ? total + right : total - right;
        }
        return total;
    }

    term() {
        let product = this.factor();
        while (this.peek() === "*") {
            this.take();
            const by = this.factor();
            product = product * by;
        }
        return product;
    }

    factor() {
        const tok = this.take();
        if (tok === "-") return -this.factor();
        if (tok === "(") {
            const inside = this.expr();
            this.take();
            return inside;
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
        return this.call(tok, args);
    }

    call(name, args) {
        const { params, body } = this.functions.get(name);
        const local = new Map();
        params.forEach((p, i) => local.set(p, args[i]));
        const result = new Parser(body, local, this.functions).expr();
        return result;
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

function readDefinitions(lines) {
    const table = new Map();
    for (const line of lines) {
        const tokens = tokenize(line);
        const params = [];
        let i = 3;
        while (tokens[i] !== ")") {
            if (tokens[i] !== ",") params.push(tokens[i]);
            i++;
        }
        table.set(tokens[1], { params, body: tokens.slice(i + 2) });
    }
    return table;
}

function runProgram(lines) {
    const functions = readDefinitions(lines.slice(0, -1));
    const last = tokenize(lines[lines.length - 1]);
    const main = new Parser(last, new Map(), functions);
    const answer = main.expr();
    return answer;
}
