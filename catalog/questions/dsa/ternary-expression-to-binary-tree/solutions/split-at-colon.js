function ternaryTree(expression) {
    // The colon that belongs to the first question mark of text.
    function matchingColon(text) {
        let unmatched = 0; // Question marks read so far whose colon has not come yet.
        for (let k = 1; k < text.length; k++) {
            if (text[k] === "?") {
                unmatched += 1;
            } else if (text[k] === ":") {
                unmatched -= 1;
                if (unmatched === 0) return k;
            }
        }
        return -1;
    }

    // Builds the subtree that text describes.
    function build(text) {
        const node = { letter: text[0], left: null, right: null };
        if (text.length > 1) {
            const colon = matchingColon(text);
            node.left = build(text.slice(2, colon));
            node.right = build(text.slice(colon + 1));
        }
        return node;
    }

    const out = [];
    const queue = [build(expression)];
    let head = 0;
    while (head < queue.length) {
        const node = queue[head];
        head += 1;
        if (node === null) {
            out.push("#");
            continue;
        }
        out.push(node.letter);
        queue.push(node.left);
        queue.push(node.right);
    }
    while (out.length > 0 && out[out.length - 1] === "#") out.pop();
    return out;
}
