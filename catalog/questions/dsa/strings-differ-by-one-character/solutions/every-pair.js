function hasOneCharDifference(strings) {
    const unique = [...new Set(strings)];
    for (let a = 0; a < unique.length; a++) {
        for (let b = a + 1; b < unique.length; b++) {
            const first = unique[a], second = unique[b];
            let differences = 0;
            for (let i = 0; i < first.length; i++) {
                if (first[i] !== second[i]) differences++;
            }
            if (differences === 1) return true;
        }
    }
    return false;
}
