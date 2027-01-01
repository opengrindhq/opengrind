function findDelayedArrivalTime(arrivalTime, delayedTime) {
    let hour = arrivalTime;
    for (let passed = 1; passed <= delayedTime; passed++) {
        hour++;
        if (hour === 24) {
            hour = 0;
        }
    }
    return hour;
}
