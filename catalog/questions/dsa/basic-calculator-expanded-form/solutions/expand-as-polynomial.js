function expandExpression(expression, evalvars, evalints) {
    const known = new Map();
    evalvars.forEach((name, i) => known.set(name, evalints[i]));
    const tokens = expression.split(" ");
    let pos = 0;

    // A table maps a key (the sorted variable names, joined by commas) to { vars, coef }.
    function single(vars, coef) {
        const poly = new Map();
        poly.set(vars.join(","), { vars, coef });
        return poly;
    }

    function add(poly, vars, coef) {
        const key = vars.join(",");
        const entry = poly.get(key);
        if (entry) {
            entry.coef += coef;
        } else {
            poly.set(key, { vars, coef });
        }
    }

    function multiply(left, right) {
        const product = new Map();
        for (const a of left.values()) {
            for (const b of right.values()) {
                const vars = [...a.vars, ...b.vars].sort();
                add(product, vars, a.coef * b.coef);
            }
        }
        return product;
    }

    function factor() {
        const token = tokens[pos++];
        if (token === "(") {
            const inner = expr();
            pos++; // the closing bracket
            return inner;
        }
        if (/^[0-9]/.test(token)) return single([], Number(token));
        if (known.has(token)) return single([], known.get(token));
        return single([token], 1);
    }

    function term() {
        let result = factor();
        while (pos < tokens.length && tokens[pos] === "*") {
            pos++;
            result = multiply(result, factor());
        }
        return result;
    }

    function expr() {
        const result = term();
        while (pos < tokens.length && (tokens[pos] === "+" || tokens[pos] === "-")) {
            const sign = tokens[pos] === "+" ? 1 : -1;
            pos++;
            for (const b of term().values()) add(result, b.vars, sign * b.coef);
        }
        return result;
    }

    const terms = [...expr().values()].filter((t) => t.coef !== 0);
    terms.sort((a, b) => {
        if (a.vars.length !== b.vars.length) return b.vars.length - a.vars.length;
        for (let i = 0; i < a.vars.length; i++) {
            if (a.vars[i] !== b.vars[i]) return a.vars[i] < b.vars[i] ? -1 : 1;
        }
        return 0;
    });
    return terms.map((t) => [String(t.coef), ...t.vars].join("*"));
}
