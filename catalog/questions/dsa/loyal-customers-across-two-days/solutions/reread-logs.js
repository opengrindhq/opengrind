function loyalCustomers(firstCustomers, firstPages, secondCustomers, secondPages) {
    const result = [];
    for (const customer of new Set(firstCustomers)) {
        const pages = new Set();
        let onDayTwo = false;
        for (let i = 0; i < firstCustomers.length; i++) {
            if (firstCustomers[i] === customer) pages.add(firstPages[i]);
        }
        for (let i = 0; i < secondCustomers.length; i++) {
            if (secondCustomers[i] === customer) {
                pages.add(secondPages[i]);
                onDayTwo = true;
            }
        }
        if (onDayTwo && pages.size >= 2) result.push(customer);
    }
    return result;
}
