function checkConstraints(constraints) {
    // An arrow [source, target, gap, sign] means target < source + gap, or <= when the sign is '<='.
    // '0' stands for the number zero, so a constant is a gap from it.
    const arrows = [];
    for (const text of constraints) {
        const [left, op, right] = text.split(' ');
        let other = '0', k = 0;
        if (right >= 'a') other = right;
        else k = parseInt(right, 10);
        if (op[0] === '<') arrows.push([other, left, k, op]);
        else arrows.push([left, other, 0 - k, op.replace('>', '<')]);
    }
    const out = new Map();
    for (const [source, target, gap, sign] of arrows) {
        if (!out.has(source)) out.set(source, []);
        out.get(source).push([target, gap, sign]);
    }

    const onChain = new Set();
    let start = '0';

    function clash(node, total, strict) {
        // The chain so far says node < start + total, or <= when no step was strict.
        const back = onChain.has(node);
        if (back) {
            return node === start && (total < 0 || (total === 0 && strict));
        }
        onChain.add(node);
        for (const [target, gap, sign] of out.get(node) || []) {
            if (clash(target, total + gap, strict || sign === '<')) return true;
        }
        onChain.delete(node);
        return false;
    }

    for (start of out.keys()) {
        if (clash(start, 0, false)) return false;
    }
    return true;
}
