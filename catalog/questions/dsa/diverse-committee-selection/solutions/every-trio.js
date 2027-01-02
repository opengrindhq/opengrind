function countCommittees(men, women) {
    const people = men + women;  // persons 0 to men - 1 are the men, the rest are the women
    let count = 0;
    for (let first = 0; first < people - 2; first++) {
        for (let second = first + 1; second < people - 1; second++) {
            for (let third = second + 1; third < people; third++) {
                const pickedMen = (first < men ? 1 : 0) + (second < men ? 1 : 0) + (third < men ? 1 : 0);
                const pickedWomen = 3 - pickedMen;
                if (pickedMen > 0 && pickedWomen > 0) count++;
            }
        }
    }
    return count;
}
