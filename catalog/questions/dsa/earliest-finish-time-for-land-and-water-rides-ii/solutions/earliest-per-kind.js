function earliestFinish(landStart, landDuration, waterStart, waterDuration) {
    let landDone = Infinity, waterDone = Infinity;  // the soonest any ride of each kind can end
    for (let i = 0; i < landStart.length; i++) {
        const landOpen = landStart[i];
        const landEnd = landOpen + landDuration[i];
        landDone = Math.min(landDone, landEnd);
    }
    for (let j = 0; j < waterStart.length; j++) {
        const waterOpen = waterStart[j];
        const waterEnd = waterOpen + waterDuration[j];
        waterDone = Math.min(waterDone, waterEnd);
    }

    let landFirst = Infinity, waterFirst = Infinity;  // the best finish for each order
    for (let j = 0; j < waterStart.length; j++) {
        const waterBegin = Math.max(landDone, waterStart[j]);
        const waterFinish = waterBegin + waterDuration[j];
        landFirst = Math.min(landFirst, waterFinish);
    }
    for (let i = 0; i < landStart.length; i++) {
        const landBegin = Math.max(waterDone, landStart[i]);
        const landFinish = landBegin + landDuration[i];
        waterFirst = Math.min(waterFirst, landFinish);
    }
    return Math.min(landFirst, waterFirst);
}
