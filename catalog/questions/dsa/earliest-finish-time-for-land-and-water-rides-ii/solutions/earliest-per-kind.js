function earliestFinish(landStart, landDuration, waterStart, waterDuration) {
    let landDone = Infinity, waterDone = Infinity;  // the soonest any ride of each kind can end
    for (let i = 0; i < landStart.length; i++) {
        const begin = landStart[i];
        const end = begin + landDuration[i];
        landDone = Math.min(landDone, end);
    }
    for (let j = 0; j < waterStart.length; j++) {
        const begin = waterStart[j];
        const end = begin + waterDuration[j];
        waterDone = Math.min(waterDone, end);
    }

    let landFirst = Infinity, waterFirst = Infinity;  // the best finish for each order
    for (let j = 0; j < waterStart.length; j++) {
        const begin = Math.max(landDone, waterStart[j]);
        const end = begin + waterDuration[j];
        landFirst = Math.min(landFirst, end);
    }
    for (let i = 0; i < landStart.length; i++) {
        const begin = Math.max(waterDone, landStart[i]);
        const end = begin + landDuration[i];
        waterFirst = Math.min(waterFirst, end);
    }
    return Math.min(landFirst, waterFirst);
}
