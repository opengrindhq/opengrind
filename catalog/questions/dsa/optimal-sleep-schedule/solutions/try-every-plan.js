function maxGoodWakeups(hours, low, high, sleeps) {
    // Try both sleeps on every night, and keep the most good wake-ups of any plan.
    const wakes = [];
    let most = 0;

    function tryFrom(night, hour) {
        if (night === sleeps.length) {
            const good = wakes.filter((wake) => wake >= low && wake <= high).length;
            most = Math.max(most, good);
            return;
        }
        for (const sleep of [sleeps[night], sleeps[night] - 1]) {
            const wake = (hour + sleep) % hours;
            wakes.push(wake);
            tryFrom(night + 1, wake);
            wakes.pop();
        }
    }

    tryFrom(0, 0);
    return most;
}
