// The position of the smallest unused letter of one case, or -1 if there is none.
function smallestLeft(s, used, wantLower) {
    let best = -1;
    for (let j = 0; j < s.length; j++) {
        const isLower = s[j] >= 'a' && s[j] <= 'z';
        if (used[j] || isLower !== wantLower) continue;
        if (best === -1 || s[j] < s[best]) best = j;
    }
    return best;
}

function sortAlternating(s) {
    const used = new Array(s.length).fill(false);
    const out = [];
    for (let place = 0; place < s.length; place++) {
        const wantLower = place % 2 === 0;
        const wanted = smallestLeft(s, used, wantLower);
        // No letter of the wanted case is left, so take one of the other case.
        const pick = wanted !== -1 ? wanted : smallestLeft(s, used, !wantLower);
        used[pick] = true;
        out.push(s[pick]);
    }
    return out.join('');
}
