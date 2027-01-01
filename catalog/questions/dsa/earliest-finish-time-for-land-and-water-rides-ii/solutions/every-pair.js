function earliestFinish(landStart, landDuration, waterStart, waterDuration) {
    let best = Infinity;
    for (let i = 0; i < landStart.length; i++) {
        const landEnd = landStart[i] + landDuration[i];
        for (let j = 0; j < waterStart.length; j++) {
            const waterEnd = waterStart[j] + waterDuration[j];
            const waterBegin = Math.max(landEnd, waterStart[j]);
            const landFirst = waterBegin + waterDuration[j];
            const landBegin = Math.max(waterEnd, landStart[i]);
            const waterFirst = landBegin + landDuration[i];
            best = Math.min(best, landFirst, waterFirst);
        }
    }
    return best;
}
