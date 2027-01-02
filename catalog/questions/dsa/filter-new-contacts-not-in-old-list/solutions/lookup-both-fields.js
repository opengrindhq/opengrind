function filterNewContacts(oldNames, oldPhones, newNames, newPhones) {
    const seenNames = new Set();
    const seenPhones = new Set();
    for (let j = 0; j < oldNames.length; j++) {
        seenNames.add(oldNames[j]);
        seenPhones.add(oldPhones[j]);
    }
    const keep = [];
    for (let i = 0; i < newNames.length; i++) {
        const nameSeen = seenNames.has(newNames[i]);
        const phoneSeen = seenPhones.has(newPhones[i]);
        if (!nameSeen && !phoneSeen) keep.push(i);
    }
    return keep;
}
