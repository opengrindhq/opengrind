function subarrayBitwiseOrs(arr) {
    const everything = new Set();
    // The distinct ORs of the runs that end at the current position.
    let endingHere = new Set();
    for (const x of arr) {
        const candidates = [];
        for (const y of endingHere) candidates.push(y | x);  // every earlier run, longer by x
        candidates.push(x);                                  // and x as a run of its own
        endingHere = new Set(candidates);
        for (const value of endingHere) everything.add(value);
    }
    return everything.size;
}
