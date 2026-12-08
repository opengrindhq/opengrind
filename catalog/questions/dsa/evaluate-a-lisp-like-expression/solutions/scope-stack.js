function evaluate(expression) {
    const tokens = expression
        .replace(/\(/g, " ( ")
        .replace(/\)/g, " ) ")
        .split(" ")
        .filter((t) => t !== "");
    let pos = 0;

    function lookup(name, scopes) {
        for (let i = scopes.length - 1; i >= 0; i--) {
            if (scopes[i].has(name)) {
                return scopes[i].get(name);
            }
        }
        return 0;
    }

    function parse(scopes) {
        const token = tokens[pos++];
        if (token !== "(") {
            if (/[a-z]/.test(token[0])) {
                return lookup(token, scopes);
            }
            return Number(token);
        }
        const op = tokens[pos++];
        if (op === "let") {
            const scope = new Map();
            const inner = scopes.concat([scope]);
            while (/[a-z]/.test(tokens[pos][0]) && tokens[pos + 1] !== ")") {
                const name = tokens[pos++];
                scope.set(name, parse(inner));
            }
            const value = parse(inner);
            pos++;
            return value;
        }
        const left = parse(scopes);
        const right = parse(scopes);
        pos++;
        return op === "add" ? left + right : left * right;
    }

    return parse([]);
}
