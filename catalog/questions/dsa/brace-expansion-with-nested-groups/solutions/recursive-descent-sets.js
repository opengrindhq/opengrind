function expandBraces(expression) {
    let pos = 0;

    const parseUnion = () => {
        const options = parseProduct();
        while (pos < expression.length && expression[pos] === ",") {
            pos++;
            for (const w of parseProduct()) options.add(w);
        }
        return options;
    };

    const parseProduct = () => {
        let words = new Set([""]);
        while (pos < expression.length && expression[pos] !== "," && expression[pos] !== "}") {
            let atom;
            if (expression[pos] === "{") {
                pos++;
                atom = parseUnion();
                pos++;  // the closing brace
            } else {
                atom = new Set([expression[pos]]);
                pos++;
            }
            const joined = new Set();
            for (const a of words) {
                for (const b of atom) joined.add(a + b);
            }
            words = joined;
        }
        return words;
    };

    return [...parseUnion()].sort();
}
