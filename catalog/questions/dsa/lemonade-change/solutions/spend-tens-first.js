function lemonadeChange(bills) {
    let fives = 0, tens = 0;
    for (const bill of bills) {
        if (bill === 5) {
            fives++;
        } else if (bill === 10) {
            if (fives === 0) {
                return false;
            }
            fives--;
            tens++;
        } else {
            // A $20 takes back a $10 and a $5 when it can. Three $5s are the fallback.
            if (tens > 0 && fives > 0) {
                tens--;
                fives--;
            } else if (fives >= 3) {
                fives -= 3;
            } else {
                return false;
            }
        }
    }
    return true;
}
