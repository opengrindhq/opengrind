function getFactors(n) {
    const result = [];
    const walk = (left, smallest, path) => {
        // A factor past the square root would leave a partner smaller than itself: out of order.
        const last = Math.floor(Math.sqrt(left));
        for (let f = smallest; f <= last; f++) {
            if (left % f !== 0) continue;
            const rest = left / f;
            result.push([...path, f, rest]);
            path.push(f);
            // Pass f, not f + 1: the same factor may be used again, but never a smaller one.
            walk(rest, f, path);
            path.pop();
        }
    };
    walk(n, 2, []);
    return result;
}
