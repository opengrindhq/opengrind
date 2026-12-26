function busyStudent(startTime, endTime, queryTime) {
    let count = 0;
    for (let i = 0; i < startTime.length; i++) {
        const start = startTime[i], end = endTime[i];
        if (start <= queryTime && queryTime <= end) {
            count++;
        }
    }
    return count;
}
