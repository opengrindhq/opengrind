function minimumLength(s) {
    const chars = [...s];
    let changed = true;
    while (changed) {
        changed = false;
        for (let i = 0; i < chars.length; i++) {
            const c = chars[i];
            const left = [];
            const right = [];
            for (let j = 0; j < i; j++) {
                if (chars[j] === c) left.push(j);
            }
            for (let j = i + 1; j < chars.length; j++) {
                if (chars[j] === c) right.push(j);
            }
            if (left.length > 0 && right.length > 0) {
                const a = left[left.length - 1];
                const b = right[0];
                // Delete the right copy first, so the left index is still valid.
                chars.splice(b, 1);
                chars.splice(a, 1);
                changed = true;
                break;
            }
        }
    }
    return chars.length;
}
