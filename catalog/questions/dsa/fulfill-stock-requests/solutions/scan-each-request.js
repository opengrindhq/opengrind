function fulfillRequests(items, counts, requests) {
    const stock = [...counts];
    const result = [];
    for (const name of requests) {
        let found = false;
        for (let i = 0; i < items.length; i++) {
            if (items[i] === name && stock[i] > 0) {
                stock[i]--;
                found = true;
                break;
            }
        }
        result.push(found);
    }
    return result;
}
