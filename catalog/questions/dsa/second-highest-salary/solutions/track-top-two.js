/**
 * @param {string[]} names
 * @param {number[]} salaries
 * @return {string}
 */
function secondHighestSalary(names, salaries) {
    let top = -1, second = -1;
    let topName = "", secondName = "";
    for (let i = 0; i < names.length; i++) {
        const salary = salaries[i];
        if (salary > top) {
            second = top;
            secondName = topName;
            top = salary;
            topName = names[i];
        } else if (salary < top && salary > second) {
            second = salary;
            secondName = names[i];
        }
    }
    return second >= 0 ? secondName : "";
}
