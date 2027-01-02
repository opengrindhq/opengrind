function studentsAboveCutoff(names, scores) {
    const kept = [];
    for (let i = 0; i < names.length; i++) {
        const name = names[i], score = scores[i];
        if (score > 80) kept.push(name);
    }
    return kept;
}
