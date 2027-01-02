function filterNewContacts(oldNames, oldPhones, newNames, newPhones) {
    const keep = [];
    for (let i = 0; i < newNames.length; i++) {
        let clash = false;
        for (let j = 0; j < oldNames.length; j++) {
            if (newNames[i] === oldNames[j] || newPhones[i] === oldPhones[j]) {
                clash = true;
                break;
            }
        }
        if (!clash) keep.push(i);
    }
    return keep;
}
