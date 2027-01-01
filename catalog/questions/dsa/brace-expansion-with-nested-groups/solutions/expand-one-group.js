function expandBraces(expression) {
    const words = new Set();

    const expand = (current) => {
        const close = current.indexOf("}");
        if (close === -1) {
            words.add(current);
            return;
        }
        // The nearest opening brace before the first closing one: nothing is nested between them.
        const start = current.lastIndexOf("{", close);
        const options = current.slice(start + 1, close).split(",");
        for (const option of options) {
            expand(current.slice(0, start) + option + current.slice(close + 1));
        }
    };

    expand(expression);
    return [...words].sort();
}
