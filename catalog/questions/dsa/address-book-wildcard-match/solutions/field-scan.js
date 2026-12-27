function addressMatch(addresses, query) {
    for (const address of addresses) {
        let matches = true;
        for (let i = 0; i < 4; i++) {
            // An empty query field accepts any value.
            if (query[i] !== "" && query[i] !== address[i]) {
                matches = false;
                break;
            }
        }
        if (matches) return true;
    }
    return false;
}
