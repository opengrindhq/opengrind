function splitTeamsEqually(numbers) {
    return numbers.map(n => n % 2 === 0 && n % 4 !== 0);
}
