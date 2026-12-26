function smallestSufficientTeam(reqSkills, people) {
    const bit = new Map();
    reqSkills.forEach((skill, i) => bit.set(skill, 1 << i));
    const full = (1 << reqSkills.length) - 1;
    // team[mask]: the smallest team found so far that knows exactly the skills in mask.
    const team = new Array(full + 1).fill(null);
    team[0] = [];
    people.forEach((skills, p) => {
        let have = 0;
        for (const s of skills) {
            have |= bit.get(s);
        }
        if (have === 0) {
            return;
        }
        for (let mask = 0; mask <= full; mask++) {
            const cur = team[mask];
            if (cur === null) {
                continue;
            }
            const nxt = mask | have;
            const grown = [...cur, p];
            const old = team[nxt];
            const kept = old === null || grown.length < old.length ? grown : old;
            team[nxt] = kept;
        }
    });
    return team[full];
}
