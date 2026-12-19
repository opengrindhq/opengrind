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
    const order = [];
    while (order.length < k) {
        let free = null;
        for (const c of letters) {
            // c is free when no arrow reaches it from a letter not yet placed
            if (!order.includes(c) && !arrows.some(([x, y]) => y === c && !order.includes(x))) {
                free = c;
                break;
            }
        }
        if (free === null) return "";
        order.push(free);
    }
    return order.join("");
}
