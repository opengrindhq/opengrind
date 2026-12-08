function subarrayBitwiseOrs(arr) {
    const everything = new Set();
    // The distinct ORs of the runs that end at the current position.
    let endingHere = new Set();
    for (const x of arr) {
        const next = new Set([x]);
        for (const y of endingHere) next.add(y | x);
        endingHere = next;
        for (const v of endingHere) everything.add(v);
    }
    return everything.size;
}
