function groupShifted(strings) {
    const findShift = (source, target) => {
        if (source.length !== target.length) return -1;
        for (let shift = 0; shift < 26; shift++) {
            let matches = true;
            for (let i = 0; i < source.length && matches; i++) {
                matches = (source.charCodeAt(i) - 97 + shift) % 26 === target.charCodeAt(i) - 97;
            }
            if (matches) return shift;
        }
        return -1; // no shift turns source into target
    };

    const groups = [];
    for (const word of strings) {
        let placed = false;
        for (const group of groups) {
            const shift = findShift(group[0], word);
            if (shift >= 0) {
                group.push(word);
                placed = true;
                break;
            }
        }
        if (!placed) groups.push([word]);
    }
    return groups;
}
