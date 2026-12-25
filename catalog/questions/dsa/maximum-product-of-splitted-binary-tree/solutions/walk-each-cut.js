function pieceTotal(top) {
    let total = 0;
    const stack = [top];
    while (stack.length > 0) {
        const node = stack.pop();
        total += node.val;
        for (const child of [node.left, node.right]) {
            if (child !== null) stack.push(child);
        }
    }
    return total;
}

function maxProduct(root) {
    const whole = pieceTotal(root);
    // Products can pass 2^53, so compare them as BigInts.
    let best = 0n;
    const waiting = [root];
    while (waiting.length > 0) {
        const above = waiting.pop();
        for (const below of [above.left, above.right]) {
            if (below === null) continue;
            waiting.push(below);
            // Cut the edge above this node, and walk everything under the cut from scratch.
            const piece = pieceTotal(below);
            const rest = whole - piece;
            const product = BigInt(piece) * BigInt(rest);
            if (product > best) best = product;
        }
    }
    return Number(best % 1000000007n);
}
