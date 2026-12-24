function predictPartyVictory(senate) {
    let seats = senate.split("");
    while (seats.includes("R") && seats.includes("D")) {
        const m = seats.length;
        const banned = new Array(m).fill(false);
        for (let i = 0; i < m; i++) {
            if (banned[i]) continue;
            // Ban the nearest opponent after this senator who still has a vote, wrapping round to the start.
            for (let step = 1; step < m; step++) {
                const j = (i + step) % m;
                if (!banned[j] && seats[j] !== seats[i]) {
                    banned[j] = true;
                    break;
                }
            }
        }
        seats = seats.filter((_, i) => !banned[i]);
    }
    return seats.includes("R") ? "Radiant" : "Dire";
}
