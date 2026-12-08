function filterNewContacts(oldNames, oldPhones, newNames, newPhones) {
    const names = new Set(oldNames);
    const phones = new Set(oldPhones);
    const keep = [];
    for (let i = 0; i < newNames.length; i++) {
        if (!names.has(newNames[i]) && !phones.has(newPhones[i])) keep.push(i);
    }
    return keep;
}
