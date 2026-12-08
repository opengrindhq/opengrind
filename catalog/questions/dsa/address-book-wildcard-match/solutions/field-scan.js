function addressMatch(addresses, query) {
    for (const address of addresses) {
        if (query.every((q, i) => q === "" || q === address[i])) {
            return true;
        }
    }
    return false;
}
