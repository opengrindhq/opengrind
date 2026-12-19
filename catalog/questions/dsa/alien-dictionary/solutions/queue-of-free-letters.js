function alienOrder(words, k) {
    const letters = [];
    for (let n = 0; n < k; n++) letters.push(String.fromCharCode(97 + n));
    const arrows = []; // [x, y]: x comes before y, each fact once
    for (let w = 0; w + 1 < words.length; w++) {
        const first = words[w], second = words[w + 1];
        let differs = false;
        for (let i = 0; i < first.length && i < second.length; i++) {
            const x = first[i], y = second[i];
            if (x !== y) {
                // The first letters that differ decide. The rest of the two words says nothing.
                if (!arrows.some(([p, q]) => p === x && q === y)) arrows.push([x, y]);
                differs = true;
                break;
            }
        }
        if (!differs && first.length > second.length) {
            return ""; // a word comes after a shorter word it starts with: no order can fix that
        }
    }
    const after = new Map(); // the letters each one must come before
    const waiting = new Map(); // how many letters must still come before each one
    for (const c of letters) {
        after.set(c, []);
        waiting.set(c, 0);
    }
    for (const [x, y] of arrows) {
        after.get(x).push(y);
        waiting.set(y, waiting.get(y) + 1);
    }
    const ready = letters.filter((c) => waiting.get(c) === 0);
    const order = [];
    while (ready.length > 0) {
        const placed = ready.pop();
        order.push(placed);
        for (const later of after.get(placed)) {
            waiting.set(later, waiting.get(later) - 1);
            if (waiting.get(later) === 0) ready.push(later);
        }
    }
    return order.length === k ? order.join("") : "";
}
