/**
 * @param {string[]} names
 * @param {number[]} salaries
 * @return {string}
 */
function secondHighestSalary(names, salaries) {
    let best = -1, second = -1;
    let bestName = "", secondName = "";
    for (let i = 0; i < names.length; i++) {
        const salary = salaries[i];
        if (salary > best) {
            second = best;
            secondName = bestName;
            best = salary;
            bestName = names[i];
        } else if (salary < best && salary > second) {
            second = salary;
            secondName = names[i];
        }
    }
    return second >= 0 ? secondName : "";
}
