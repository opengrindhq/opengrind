function strictRunAlerts(temps) {
    const alerts = [];
    let run = 1;
    for (let i = 1; i < temps.length; i++) {
        const before = temps[i - 1];
        if (temps[i] > before) run++;
        else run = 1;
        if (run >= 5) alerts.push(i);
    }
    return alerts;
}
