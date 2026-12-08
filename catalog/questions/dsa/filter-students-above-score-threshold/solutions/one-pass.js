function studentsAboveCutoff(names, scores) {
    const out = [];
    for (let i = 0; i < names.length; i++) {
        if (scores[i] > 80) out.push(names[i]);
    }
    return out;
}
