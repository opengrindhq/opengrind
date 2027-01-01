function findDelayedArrivalTime(arrivalTime, delayedTime) {
    const total = arrivalTime + delayedTime;
    const hour = total % 24;
    return hour;
}
