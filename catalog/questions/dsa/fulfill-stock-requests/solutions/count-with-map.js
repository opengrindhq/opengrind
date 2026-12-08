function fulfillRequests(items, counts, requests) {
    const stock = new Map();
    for (let i = 0; i < items.length; i++) {
        stock.set(items[i], counts[i]);
    }
    const result = [];
    for (const name of requests) {
        const left = stock.has(name) ? stock.get(name) : 0;
        if (left > 0) {
            stock.set(name, left - 1);
            result.push(true);
        } else {
            result.push(false);
        }
    }
    return result;
}
