function predictPartyVictory(senate) {
    const n = senate.length;
    const radiant = [];
    const dire = [];
    for (let i = 0; i < n; i++) {
        if (senate[i] === 'R') radiant.push(i);
        else dire.push(i);
    }
    let rh = 0, dh = 0;
    while (rh < radiant.length && dh < dire.length) {
        const r = radiant[rh++], d = dire[dh++];
        if (r < d) radiant.push(r + n);
        else dire.push(d + n);
    }
    return rh < radiant.length ? "Radiant" : "Dire";
}
