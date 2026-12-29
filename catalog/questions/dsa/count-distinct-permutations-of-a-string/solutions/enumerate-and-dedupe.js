function countDistinctPermutations(s) {
    const order = Array.from(s, (_, i) => i);
    const found = new Set();
    do {  // an ordering of the positions, so equal letters stay apart
        const word = order.map((i) => s[i]).join("");
        found.add(word);
    } while (nextOrder(order));
    return found.size;
}

// Rearranges order into the next one in dictionary order, or returns false after the last.
function nextOrder(order) {
    let a = order.length - 2;
    while (a >= 0 && order[a] > order[a + 1]) a--;
    if (a < 0) return false;
    let b = order.length - 1;
    while (order[b] < order[a]) b--;
    [order[a], order[b]] = [order[b], order[a]];
    for (let left = a + 1, right = order.length - 1; left < right; left++, right--) {
        [order[left], order[right]] = [order[right], order[left]];
    }
    return true;
}
