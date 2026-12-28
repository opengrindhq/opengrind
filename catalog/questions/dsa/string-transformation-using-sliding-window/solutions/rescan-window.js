function transformString(s, k) {
    const rest = s.split('');
    const out = [];
    while (rest.length > 0) {
        const window = rest.slice(0, k);
        let smallest = window[0];
        for (const c of window) {
            if (c < smallest) smallest = c;
        }
        const spot = window.indexOf(smallest);
        rest.splice(spot, 1);
        out.push(smallest);
    }
    return out.join('');
}
