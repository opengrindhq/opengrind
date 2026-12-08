function filterBranch(records) {
    const out = [];
    for (const line of records) {
        const [sid, name, branch] = line.split(',');
        if (branch === 'Foundry') {
            out.push(`ID: ${sid}, Name: ${name}, Branch: ${branch}`);
        }
    }
    if (out.length === 0) {
        return ['No students found in the Foundry branch.'];
    }
    return out;
}
