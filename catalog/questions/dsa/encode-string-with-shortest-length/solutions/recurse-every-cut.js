function encodeString(s) {
    function shortest(piece) {
        const size = piece.length;
        let best = piece;
        // Cut the piece in two, and encode each side on its own.
        for (let cut = 1; cut < size; cut++) {
            const left = shortest(piece.slice(0, cut));
            const right = shortest(piece.slice(cut));
            const joined = left + right;
            if (joined.length < best.length) best = joined;
        }
        // Write the whole piece as one part, repeated.
        for (let part = 1; part < size; part++) {
            if (size % part === 0 && piece.slice(0, part).repeat(size / part) === piece) {
                const repeated = `${size / part}[${shortest(piece.slice(0, part))}]`;
                if (repeated.length < best.length) best = repeated;
            }
        }
        return best;
    }

    return shortest(s);
}
