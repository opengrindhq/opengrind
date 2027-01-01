/**
 * @param {number[]} coefficients
 * @param {number[]} degrees
 * @return {number[][]}
 */
function combineLikeTerms(coefficients, degrees) {
    const combined = [];
    for (let i = 0; i < coefficients.length; i++) {
        const coefficient = coefficients[i];
        const degree = degrees[i];
        let place = 0;
        while (place < combined.length && combined[place][1] !== degree) place++;
        if (place === combined.length) combined.push([0, degree]);
        combined[place][0] += coefficient;
    }
    combined.sort((a, b) => b[1] - a[1]);
    return combined.filter((entry) => entry[0] !== 0);
}
