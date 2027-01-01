const MOD = 1000000007n;

// Turns order into the next one in counting order, or returns false after the last.
function nextOrder(order) {
    let i = order.length - 2;
    while (i >= 0 && order[i] > order[i + 1]) i--;
    if (i < 0) return false;
    let j = order.length - 1;
    while (order[j] < order[i]) j--;
    [order[i], order[j]] = [order[j], order[i]];
    for (let a = i + 1, b = order.length - 1; a < b; a++, b--) {
        [order[a], order[b]] = [order[b], order[a]];
    }
    return true;
}

function countSentenceAnagrams(s) {
    let total = 1n;
    for (const word of s.split(' ')) {
        const seen = new Set();
        const order = Array.from(word, (_, i) => i);
        do {
            let spelled = '';
            for (const i of order) spelled += word[i];
            seen.add(spelled);
        } while (nextOrder(order));
        total = total * BigInt(seen.size) % MOD;
    }
    return Number(total);
}
