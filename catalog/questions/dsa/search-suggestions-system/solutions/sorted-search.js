function suggestedProducts(products, searchWord) {
    const ordered = [...products].sort();
    const answer = [];
    for (let end = 1; end <= searchWord.length; end++) {
        const prefix = searchWord.slice(0, end);
        const found = [];
        let i = lowerBound(ordered, prefix);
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
        if (items[mid] < key) lo = mid + 1;
        else hi = mid;
    }
    return lo;
}
