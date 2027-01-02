function studentsAboveCutoff(names, scores) {
    const students = names.map((name, j) => [name, scores[j]]);
    let i = 0;
    while (i < students.length) {
        const score = students[i][1];
        if (score > 80) {
            i++;
        } else {
            students.splice(i, 1); // everyone after this place moves one place left
        }
    }
    return students.map(([name]) => name);
}
