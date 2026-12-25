/**
 * @param {number[][]} classes
 * @param {number} extraStudents
 * @return {number}
 */
function maxAverageRatio(classes, extraStudents) {
    const n = classes.length;
    const passes = classes.map((c) => c[0]);
    const totals = classes.map((c) => c[1]);
    const ratios = classes.map(([p, t]) => p / t);
    const raised = new Array(n).fill(0);
    for (let k = 0; k < extraStudents; k++) {
        let best = 0; // the class whose ratio would rise the most
        for (let i = 0; i < n; i++) {
            // What this class's ratio would be with this student in it.
            raised[i] = (passes[i] + 1) / (totals[i] + 1);
            if (raised[i] - ratios[i] > raised[best] - ratios[best]) best = i;
        }
        passes[best]++;
        totals[best]++;
        ratios[best] = raised[best];
    }
    let average = 0;
    for (const ratio of ratios) average += ratio / n;
    return average;
}
