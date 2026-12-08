function strictRunAlerts(temps) {
    const alerts = [];
    let run = 1;
    for (let i = 1; i < temps.length; i++) {
        if (temps[i] > temps[i - 1]) run++;
        else run = 1;
        if (run >= 5) alerts.push(i);
    }
    return alerts;
}
