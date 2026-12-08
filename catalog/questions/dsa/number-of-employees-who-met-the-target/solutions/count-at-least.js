function numberOfEmployeesWhoMetTarget(hours, target) {
    let count = 0;
    for (const h of hours) {
        if (h >= target) count++;
    }
    return count;
}
