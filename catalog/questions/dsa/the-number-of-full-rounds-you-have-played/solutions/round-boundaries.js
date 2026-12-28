/**
 * @param {string} loginTime
 * @param {string} logoutTime
 * @return {number}
 */
function numberOfRounds(loginTime, logoutTime) {
    const minutes = (clock) => {
        const [hours, mins] = clock.split(":").map(Number);
        return hours * 60 + mins;
    };
    const start = minutes(loginTime);
    let end = minutes(logoutTime);
    if (end < start) end += 24 * 60;
    const firstStart = Math.ceil(start / 15) * 15; // the first round that starts at or after the login
    const lastEnd = Math.floor(end / 15) * 15; // the last round that ends at or before the logout
    const rounds = (lastEnd - firstStart) / 15;
    return Math.max(0, rounds); // below 0 when login and logout fall inside one round
}
