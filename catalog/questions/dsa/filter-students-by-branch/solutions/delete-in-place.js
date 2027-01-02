function filterBranch(records) {
    const kept = records.slice();
    let i = 0;
    while (i < kept.length) {
        const [sid, name, branch] = kept[i].split(',');
        if (branch === 'Foundry') {
            kept[i] = `ID: ${sid}, Name: ${name}, Branch: ${branch}`;
            i++;
        } else {
            const moved = kept.length - i - 1;
            for (let j = i; j < i + moved; j++) {
                kept[j] = kept[j + 1];
            }
            kept.pop();
        }
    }
    if (kept.length === 0) {
        return ['No students found in the Foundry branch.'];
    }
    return kept;
}
