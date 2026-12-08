function earliestFinish(landStart, landDuration, waterStart, waterDuration) {
    let landDone = Infinity, waterDone = Infinity;
    for (let i = 0; i < landStart.length; i++) landDone = Math.min(landDone, landStart[i] + landDuration[i]);
    for (let j = 0; j < waterStart.length; j++) waterDone = Math.min(waterDone, waterStart[j] + waterDuration[j]);
    let landFirst = Infinity, waterFirst = Infinity;
    for (let j = 0; j < waterStart.length; j++) landFirst = Math.min(landFirst, Math.max(landDone, waterStart[j]) + waterDuration[j]);
    for (let i = 0; i < landStart.length; i++) waterFirst = Math.min(waterFirst, Math.max(waterDone, landStart[i]) + landDuration[i]);
    return Math.min(landFirst, waterFirst);
}
