function permute(nums) {
    let perms = [[]];
    for (const value of nums) {
        const grown = [];
        for (const perm of perms) {
            for (let slot = 0; slot <= perm.length; slot++) {
                grown.push([...perm.slice(0, slot), value, ...perm.slice(slot)]);
            }
        }
        perms = grown;
    }
    return perms;
}
