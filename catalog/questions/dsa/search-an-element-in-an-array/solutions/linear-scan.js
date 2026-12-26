function checkPresence(arr, queries) {
    const out = [];
    for (const x of queries) {
        let found = 0;
        for (const v of arr) {
            if (v === x) {
                found = 1;
                break;
            }
        }
        out.push(found);
    }
    return out;
}
