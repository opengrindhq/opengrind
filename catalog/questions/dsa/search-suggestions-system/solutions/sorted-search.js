function suggestedProducts(products, searchWord) {
    const ordered = [...products].sort();
    const answer = [];
    for (let end = 1; end <= searchWord.length; end++) {
        const prefix = searchWord.slice(0, end);
        const start = lowerBound(ordered, prefix);
        const found = [];
        let i = start;
        while (i < ordered.length && found.length < 3 && ordered[i].startsWith(prefix)) {
            found.push(ordered[i]);
            i++;
        }
        answer.push(found);
    }
    return answer;
}

function lowerBound(items, key) {
    let lo = 0, hi = items.length;
    while (lo < hi) {
        const mid = (lo + hi) >> 1;
        const value = items[mid];
        if (value < key) lo = mid + 1;  // mid and every name before it are smaller than key
        else hi = mid;  // mid and every name after it are not smaller
    }
    return lo;
}
