function smallestSufficientTeam(reqSkills, people) {
    // Look for a group with `size` more people, taken from start onward, that leaves no skill missing.
    function firstCover(start, size, group, known) {
        if (size === 0) {
            const missing = reqSkills.filter((s) => !known.has(s));
            return missing.length === 0 ? group : null;
        }
        for (let i = start; i < people.length; i++) {
            const found = firstCover(i + 1, size - 1, [...group, i], new Set([...known, ...people[i]]));
            if (found !== null) {
                return found;
            }
        }
        return null;
    }

    for (let size = 1; ; size++) {
        const found = firstCover(0, size, [], new Set());
        if (found !== null) {
            return found;
        }
    }
}
