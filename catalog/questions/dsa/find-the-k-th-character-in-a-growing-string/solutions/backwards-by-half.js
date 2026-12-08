function kthCharacter(k, operations) {
    let index = k - 1;  // zero-based position
    let shifts = 0;
    // Before operation i the word has 2^i letters. A position in the newer half came from the older half,
    // shifted once more when the operation was a 1.
    for (let i = operations.length - 1; i >= 0; i--) {
        const half = 2 ** i;
        if (index >= half) {
            index -= half;
            if (operations[i] === 1) shifts++;
        }
    }
    return String.fromCharCode(97 + (shifts % 26));
}
