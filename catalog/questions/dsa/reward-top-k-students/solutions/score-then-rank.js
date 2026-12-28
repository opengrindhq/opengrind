function topStudents(positiveFeedback, negativeFeedback, report, studentId, k) {
    const good = new Set(positiveFeedback);
    const bad = new Set(negativeFeedback);
    const points = new Map();
    report.forEach((text, i) => {
        const words = text.split(" ");
        let score = 0;
        for (const word of words) {
            if (good.has(word)) {
                score += 3;
            } else if (bad.has(word)) {
                score -= 1;
            }
        }
        points.set(studentId[i], score);
    });
    const ranked = [...studentId].sort((a, b) =>
        points.get(a) !== points.get(b) ? points.get(b) - points.get(a) : a - b);
    const top = ranked.slice(0, k);
    return top;
}
