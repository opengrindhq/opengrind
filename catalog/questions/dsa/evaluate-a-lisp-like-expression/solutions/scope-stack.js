function evaluate(expression) {
    const tokens = expression
        .replace(/\(/g, " ( ")
        .replace(/\)/g, " ) ")
        .split(" ")
        .filter((t) => t !== "");
    let pos = 0;

    // Checks the newest table first, so the nearest let wins.
    function lookup(name, scopes) {
        for (let i = scopes.length - 1; i >= 0; i--) {
            const table = scopes[i];
            if (table.has(name)) {
                return table.get(name);
            }
        }
        return 0;
    }

    // Reads exactly one expression, starting at pos, and returns its value.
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
            // A name followed by something other than the closing parenthesis starts a pair.
            while (/[a-z]/.test(tokens[pos][0]) && tokens[pos + 1] !== ")") {
                const name = tokens[pos++];
                scope.set(name, parse(inner));
            }
            const body = parse(inner);
            pos++;
            return body;
        }
        const left = parse(scopes);
        const right = parse(scopes);
        const result = op === "add" ? left + right : left * right;
        pos++;
        return result;
    }

    return parse([]);
}
